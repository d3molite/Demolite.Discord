using Demolite.Core.Models;

namespace Demolite.Discord.AntiSpam.Interfaces;

public interface IModerationRepository
{
	/// <summary>
	/// Times out the user in the guild until the given time. Fails when Discord rejects the request.
	/// </summary>
	Task<Result> TimeOutAsync(ulong guildId, ulong userId, DateTimeOffset until, string auditLogReason);

	/// <summary>
	/// Deletes the messages in the channel. Fails when Discord rejects a request.
	/// </summary>
	Task<Result> DeleteMessagesAsync(ulong channelId, IReadOnlyList<ulong> messageIds);
}
