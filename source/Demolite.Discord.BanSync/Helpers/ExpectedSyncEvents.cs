using System.Collections.Concurrent;
using System.Diagnostics.CodeAnalysis;

namespace Demolite.Discord.BanSync.Helpers;

public sealed class ExpectedSyncEvents(TimeProvider timeProvider)
{
	private static readonly TimeSpan Lifetime = TimeSpan.FromMinutes(1);

	private readonly ConcurrentDictionary<(ulong GuildId, ulong UserId), (string Origin, DateTimeOffset ExpectedAt)> _events = new();

	/// <summary>
	/// Remembers that an event for the user in the guild is expected, caused by a sync from the original guild.
	/// </summary>
	public void Add(ulong guildId, ulong userId, string originGuildName)
		=> _events[(guildId, userId)] = (originGuildName, timeProvider.GetUtcNow());

	/// <summary>
	/// Forgets the expected event for the user in the guild.
	/// </summary>
	public void Remove(ulong guildId, ulong userId) => _events.TryRemove((guildId, userId), out _);

	/// <summary>
	/// Removes the expected event for the user in the guild and returns its original guild.
	/// Returns false when no event is expected or the expectation is older than one minute.
	/// </summary>
	public bool TryTake(ulong guildId, ulong userId, [NotNullWhen(true)] out string? originGuildName)
	{
		originGuildName = null;

		if (!_events.TryRemove((guildId, userId), out var expected))
			return false;

		if (timeProvider.GetUtcNow() - expected.ExpectedAt > Lifetime)
			return false;

		originGuildName = expected.Origin;
		return true;
	}
}
