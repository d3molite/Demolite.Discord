using NetCord;
using NetCord.Gateway;
using NetCord.Rest;

namespace Demolite.Discord.Logging.Interfaces;

public interface ILoggingService
{
	public Task LogDefault(ulong guildId, EmbedProperties[] embed);

	public Task LogCritical(ulong guildId, EmbedProperties[] embed);
	
	public Task LogMessageDeleted(ulong guildId, ulong channelId, ulong messageId);
	
	public Task LogMessagesDeleted(ulong guildId, ulong channelId, IReadOnlyList<ulong> messageIds);

	public Task LogMessageUpdated(Message editedMessage);
	
	public Task LogUserBanned(ulong guildId, User user, RestGuild? syncGuild = null);
	
	public Task LogUserUnbanned(ulong guildId, User user, RestGuild? syncGuild = null);

	public Task LogUserJoined(ulong guildId, User user);

	public Task LogUserLeft(ulong guildId, User user);

	public Task LogUserTimedOut(ulong guildId, User user);

	/// <summary>
	/// Logs in the critical log channel that the user could not be timed out, with the reason.
	/// </summary>
	public Task LogTimeoutFailed(ulong guildId, User user, string reason);

	/// <summary>
	/// Logs in the critical log channel that spam messages of the user in the channel could not be deleted, with the reason.
	/// </summary>
	public Task LogSpamDeletionFailed(ulong guildId, User user, ulong channelId, string reason);
}