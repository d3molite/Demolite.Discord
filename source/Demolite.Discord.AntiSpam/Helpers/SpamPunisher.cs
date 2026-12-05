using Demolite.Discord.AntiSpam.Interfaces;
using Demolite.Discord.Logging.Interfaces;
using NetCord;
using NetCord.Gateway;

namespace Demolite.Discord.AntiSpam.Helpers;

public class SpamPunisher(IModerationRepository repository, ILoggingService loggingService, TimeProvider timeProvider)
	: ISpamPunisher
{
	private const string AuditLogReason = "Spam detected";

	private static readonly TimeSpan TimeoutDuration = TimeSpan.FromDays(3);

	/// <summary>
	/// Deletes the spam messages of the user, one request group per channel, and logs failures.
	/// </summary>
	public async Task DeleteMessagesAsync(ulong guildId, User user, IEnumerable<Message> messages)
	{
		foreach (var channelMessages in messages.GroupBy(message => message.ChannelId))
		{
			var messageIds = channelMessages.Select(message => message.Id).Distinct().ToList();
			var result = await repository.DeleteMessagesAsync(channelMessages.Key, messageIds);

			if (!result.IsSuccess)
				await loggingService.LogSpamDeletionFailed(guildId, user, channelMessages.Key, result.Error!.Message);
		}
	}

	/// <summary>
	/// Times out the user and logs the timeout or its failure.
	/// </summary>
	public async Task TimeOutAsync(ulong guildId, User user)
	{
		var timeoutEnd = timeProvider.GetUtcNow().Add(TimeoutDuration);
		var result = await repository.TimeOutAsync(guildId, user.Id, timeoutEnd, AuditLogReason);

		if (result.IsSuccess)
			await loggingService.LogUserTimedOut(guildId, user);
		else
			await loggingService.LogTimeoutFailed(guildId, user, result.Error!.Message);
	}
}
