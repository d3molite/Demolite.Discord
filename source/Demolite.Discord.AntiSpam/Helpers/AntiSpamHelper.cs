using Demolite.Discord.AntiSpam.Interfaces;
using Demolite.Discord.Core.Configuration;
using NetCord.Gateway;
using Serilog;

namespace Demolite.Discord.AntiSpam.Helpers;

public class AntiSpamHelper(GuildConfig[] guildConfigs, ISpamPunisher punisher, TimeProvider timeProvider)
{
	private const int MaxMessagesPerUser = 10;

	private static readonly TimeSpan MessageLifetime = TimeSpan.FromMinutes(5);
	private static readonly TimeSpan DeleteDelay = TimeSpan.FromSeconds(2);

	private readonly object _lock = new();
	private readonly Dictionary<GuildUser, List<Message>> _recentMessages = [];
	private readonly Dictionary<GuildUser, PendingPunishment> _pendingPunishments = [];

	private readonly HashSet<ulong> _honeyPots = [..guildConfigs.Select(x => x.GuardConfig?.HoneyPotChannelId).OfType<ulong>()];

	/// <summary>
	/// Tracks the message and starts a single punishment per user as soon as spam is detected.
	/// Only the repeated messages are deleted. Returns the started punishment, or a completed task when none started.
	/// </summary>
	public Task CheckForSpam(Message message)
	{
		if (message.GuildId is not { } guildId || IsExcluded(message))
			return Task.CompletedTask;

		lock (_lock)
		{
			var key = new GuildUser(guildId, message.Author.Id);

			if (_pendingPunishments.TryGetValue(key, out var pending))
			{
				if (pending.Matches(message))
					pending.Messages.Add(message);

				return Task.CompletedTask;
			}

			var recent = Track(key, message);

			if (!TryFindSpamPatterns(message, recent, out var patterns))
				return Task.CompletedTask;

			_recentMessages.Remove(key);

			var punishment = new PendingPunishment(patterns);
			punishment.Messages.AddRange(recent.Where(tracked => tracked.Id == message.Id || punishment.Matches(tracked)));
			_pendingPunishments[key] = punishment;

			return PunishAfterDelayAsync(key, message.Author, punishment);
		}
	}

	/// <summary>
	/// Removes expired messages and users without remaining messages.
	/// </summary>
	public void RemoveExpiredMessages()
	{
		lock (_lock)
		{
			var oldestAllowed = timeProvider.GetUtcNow() - MessageLifetime;

			foreach (var (key, messages) in _recentMessages)
			{
				messages.RemoveAll(x => x.CreatedAt < oldestAllowed);

				if (messages.Count == 0)
					_recentMessages.Remove(key);
			}
		}
	}

	private async Task PunishAfterDelayAsync(GuildUser key, NetCord.User user, PendingPunishment punishment)
	{
		try
		{
			// Collect messages which arrive while the spam is still running.
			await Task.Delay(DeleteDelay, timeProvider);

			await punisher.TimeOutAsync(key.GuildId, user);

			var batch = TakeUnhandledMessages(key, punishment.Messages);

			while (batch.Length > 0)
			{
				await punisher.DeleteMessagesAsync(key.GuildId, user, batch);
				batch = TakeUnhandledMessages(key, punishment.Messages);
			}

			Log.Information("Spam detected by {User}", user);
		}
		catch (Exception ex)
		{
			Log.Error(ex, "Could not punish spam by {User}", user);
		}
	}

	/// <summary>
	/// Removes and returns the pending messages. Ends the pending state once none are left.
	/// </summary>
	private Message[] TakeUnhandledMessages(GuildUser key, List<Message> pending)
	{
		lock (_lock)
		{
			var batch = pending.ToArray();
			pending.Clear();

			if (batch.Length == 0)
				_pendingPunishments.Remove(key);

			return batch;
		}
	}

	/// <summary>
	/// Adds the message to the tracked messages of the user and drops the oldest beyond the limit.
	/// </summary>
	private List<Message> Track(GuildUser key, Message message)
	{
		if (!_recentMessages.TryGetValue(key, out var recent))
			recent = _recentMessages[key] = [];

		recent.Add(message);

		if (recent.Count > MaxMessagesPerUser)
			recent.RemoveAt(0);

		return recent;
	}

	/// <summary>
	/// Finds what to punish: the patterns of a honeypot message, or a pattern repeated too often in the tracked messages.
	/// </summary>
	private bool TryFindSpamPatterns(Message message, List<Message> recent, out IReadOnlyCollection<SpamPattern> patterns)
	{
		if (_honeyPots.Contains(message.ChannelId))
		{
			patterns = SpamPattern.From(message).ToList();
			return true;
		}

		if (SpamDetector.TryDetect(recent, out var pattern))
		{
			patterns = [pattern];
			return true;
		}

		patterns = [];
		return false;
	}

	private bool IsExcluded(Message message)
	{
		var config = guildConfigs.FirstOrDefault(x => x.Id == message.GuildId);

		return config?.GuardConfig?.AntispamExceptions.Any(x => message.Content.StartsWith(x)) == true;
	}

	private readonly record struct GuildUser(ulong GuildId, ulong UserId);

	private sealed class PendingPunishment(IReadOnlyCollection<SpamPattern> patterns)
	{
		public List<Message> Messages { get; } = [];

		/// <summary>
		/// Tells whether the message repeats one of the punished patterns.
		/// </summary>
		public bool Matches(Message message) => patterns.Any(pattern => pattern.Matches(message));
	}
}
