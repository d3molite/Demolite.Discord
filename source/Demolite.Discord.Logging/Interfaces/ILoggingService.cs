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
	
	/// <summary>
	/// Logs in the critical log channel that the user was banned in the guild.
	/// </summary>
	public Task LogUserBanned(ulong guildId, User user);

	/// <summary>
	/// Logs in the critical log channel that the user was banned in the guild by ban sync from the original guild.
	/// </summary>
	public Task LogUserBannedBySync(ulong guildId, User user, string originGuildName);

	/// <summary>
	/// Logs in the critical log channel that the user was unbanned in the guild.
	/// </summary>
	public Task LogUserUnbanned(ulong guildId, User user);

	/// <summary>
	/// Logs in the critical log channel that the user was unbanned in the guild by ban sync from the original guild.
	/// </summary>
	public Task LogUserUnbannedBySync(ulong guildId, User user, string originGuildName);

	/// <summary>
	/// Logs in the critical log channel of the guild that the ban from the original guild could not be synced, with the reason.
	/// </summary>
	public Task LogBanSyncFailed(ulong guildId, User user, string originGuildName, string reason);

	/// <summary>
	/// Logs in the critical log channel of the guild that the unban from the original guild could not be synced, with the reason.
	/// </summary>
	public Task LogUnbanSyncFailed(ulong guildId, User user, string originGuildName, string reason);

	/// <summary>
	/// Logs in the critical log channel that the bot's nickname could not be set, with the reason.
	/// </summary>
	public Task LogNicknameFailed(ulong guildId, string nickname, string reason);

	/// <summary>
	/// Logs in the critical log channel that the bot's nickname could not be reset, with the reason.
	/// </summary>
	public Task LogNicknameResetFailed(ulong guildId, string reason);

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

	/// <summary>
	/// Logs in the critical log channel that the user's feedback could not be posted, with the reason.
	/// </summary>
	public Task LogFeedbackFailed(ulong guildId, User user, string reason);
}