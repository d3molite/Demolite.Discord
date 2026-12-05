using Demolite.Discord.Core.Extensions;
using Demolite.Discord.Logging.Extensions;
using Demolite.Discord.Logging.Resources;
using NetCord;
using NetCord.Rest;
using Serilog;

namespace Demolite.Discord.Logging.Services;

public partial class LoggingService
{
	/// <summary>
	/// Logs in the critical log channel that the user was banned in the guild.
	/// </summary>
	public Task LogUserBanned(ulong guildId, User user)
	{
		var culture = GetLoggingCulture(guildId);
		return LogCritical(guildId, [RedEmbed(UserBannedField(user, culture))]);
	}

	/// <summary>
	/// Logs in the critical log channel that the user was banned in the guild by ban sync from the original guild.
	/// </summary>
	public Task LogUserBannedBySync(ulong guildId, User user, string originGuildName)
	{
		var culture = GetLoggingCulture(guildId);

		return LogCritical(guildId, [RedEmbed(
			UserBannedField(user, culture),
			Field(
				Resources.GetResource(_ => LoggingResource.Header_UserBanned_Sync, culture),
				Resources.GetResource(_ => LoggingResource.Body_UserBanned_Sync, culture).Format(originGuildName)))]);
	}

	/// <summary>
	/// Logs in the critical log channel that the user was unbanned in the guild.
	/// </summary>
	public Task LogUserUnbanned(ulong guildId, User user)
	{
		var culture = GetLoggingCulture(guildId);
		return LogCritical(guildId, [RedEmbed(UserUnbannedField(user, culture))]);
	}

	/// <summary>
	/// Logs in the critical log channel that the user was unbanned in the guild by ban sync from the original guild.
	/// </summary>
	public Task LogUserUnbannedBySync(ulong guildId, User user, string originGuildName)
	{
		var culture = GetLoggingCulture(guildId);

		return LogCritical(guildId, [RedEmbed(
			UserUnbannedField(user, culture),
			Field(
				Resources.GetResource(_ => LoggingResource.Header_UserBanned_Sync, culture),
				Resources.GetResource(_ => LoggingResource.Body_UserUnbanned_Sync, culture).Format(originGuildName)))]);
	}

	/// <summary>
	/// Logs in the critical log channel of the guild that the ban from the original guild could not be synced, with the reason.
	/// </summary>
	public Task LogBanSyncFailed(ulong guildId, User user, string originGuildName, string reason)
	{
		var culture = GetLoggingCulture(guildId);

		return LogCritical(guildId, [RedEmbed(Field(
			Resources.GetResource(_ => LoggingResource.Header_SyncFailed, culture),
			Resources.GetResource(_ => LoggingResource.Body_BanSyncFailed, culture)
				.Format(user.EmbedUser(), originGuildName, reason)))]);
	}

	/// <summary>
	/// Logs in the critical log channel of the guild that the unban from the original guild could not be synced, with the reason.
	/// </summary>
	public Task LogUnbanSyncFailed(ulong guildId, User user, string originGuildName, string reason)
	{
		var culture = GetLoggingCulture(guildId);

		return LogCritical(guildId, [RedEmbed(Field(
			Resources.GetResource(_ => LoggingResource.Header_SyncFailed, culture),
			Resources.GetResource(_ => LoggingResource.Body_UnbanSyncFailed, culture)
				.Format(user.EmbedUser(), originGuildName, reason)))]);
	}

	private static EmbedFieldProperties UserBannedField(User user, string? culture)
		=> Field(
			Resources.GetResource(_ => LoggingResource.Header_UserBanned, culture),
			Resources.GetResource(_ => LoggingResource.Body_UserBanned, culture).Format(user.EmbedUser()));

	private static EmbedFieldProperties UserUnbannedField(User user, string? culture)
		=> Field(
			Resources.GetResource(_ => LoggingResource.Header_UserUnbanned, culture),
			Resources.GetResource(_ => LoggingResource.Body_UserUnbanned, culture).Format(user.EmbedUser()));
	
	public Task LogUserTimedOut(ulong guildId, User user)
	{
		var culture = GetLoggingCulture(guildId);
		return LogCritical(guildId, [UserTimedOutEmbed(culture, user)]);
	}

	private EmbedProperties UserTimedOutEmbed(string? culture, User user)
	{
		return new EmbedProperties()
		{
			Fields =
			[
				new()
				{
					Name = Resources.GetResource(_ => LoggingResource.Header_UserTimedOut, culture),
					Value = Resources.GetResource(_ => LoggingResource.Body_UserTimedOut, culture)
						.Format(user.EmbedUser()),
					Inline = false
				}
			],
			Color = new Color(0xFF0000)
		};
	}

	/// <summary>
	/// Logs in the critical log channel that the user could not be timed out, with the reason.
	/// </summary>
	public Task LogTimeoutFailed(ulong guildId, User user, string reason)
	{
		var culture = GetLoggingCulture(guildId);

		return LogCritical(guildId, [RedEmbed(Field(
			Resources.GetResource(_ => LoggingResource.Header_TimeoutFailed, culture),
			Resources.GetResource(_ => LoggingResource.Body_TimeoutFailed, culture).Format(user.EmbedUser(), reason)))]);
	}

	/// <summary>
	/// Logs in the critical log channel that spam messages of the user in the channel could not be deleted, with the reason.
	/// </summary>
	public Task LogSpamDeletionFailed(ulong guildId, User user, ulong channelId, string reason)
	{
		var culture = GetLoggingCulture(guildId);

		return LogCritical(guildId, [RedEmbed(Field(
			Resources.GetResource(_ => LoggingResource.Header_SpamDeletionFailed, culture),
			Resources.GetResource(_ => LoggingResource.Body_SpamDeletionFailed, culture)
				.Format(user.EmbedUser(), channelId, reason)))]);
	}

	/// <summary>
	/// Logs in the critical log channel that the bot's nickname could not be set, with the reason.
	/// </summary>
	public Task LogNicknameFailed(ulong guildId, string nickname, string reason)
	{
		var culture = GetLoggingCulture(guildId);

		return LogCritical(guildId, [RedEmbed(Field(
			Resources.GetResource(_ => LoggingResource.Header_NicknameFailed, culture),
			Resources.GetResource(_ => LoggingResource.Body_NicknameFailed, culture).Format(nickname, reason)))]);
	}

	/// <summary>
	/// Logs in the critical log channel that the bot's nickname could not be reset, with the reason.
	/// </summary>
	public Task LogNicknameResetFailed(ulong guildId, string reason)
	{
		var culture = GetLoggingCulture(guildId);

		return LogCritical(guildId, [RedEmbed(Field(
			Resources.GetResource(_ => LoggingResource.Header_NicknameFailed, culture),
			Resources.GetResource(_ => LoggingResource.Body_NicknameResetFailed, culture).Format(reason)))]);
	}

	/// <summary>
	/// Logs in the critical log channel that the user's feedback could not be posted, with the reason.
	/// </summary>
	public Task LogFeedbackFailed(ulong guildId, User user, string reason)
	{
		var culture = GetLoggingCulture(guildId);

		return LogCritical(guildId, [RedEmbed(Field(
			Resources.GetResource(_ => LoggingResource.Header_FeedbackFailed, culture),
			Resources.GetResource(_ => LoggingResource.Body_FeedbackFailed, culture).Format(user.EmbedUser(), reason)))]);
	}

	/// <summary>
	/// Creates a red embed with the fields.
	/// </summary>
	private static EmbedProperties RedEmbed(params EmbedFieldProperties[] fields)
		=> new() { Fields = fields, Color = new Color(0xFF0000) };

	/// <summary>
	/// Creates a field that is not shown inline.
	/// </summary>
	private static EmbedFieldProperties Field(string name, string value)
		=> new() { Name = name, Value = value, Inline = false };

	public Task LogUserJoined(ulong guildId, User user)
	{
		var culture = GetLoggingCulture(guildId);
		return LogDefault(guildId, [UserJoinedEmbed(culture, user)]);
	}
	
	private EmbedProperties UserJoinedEmbed(string? culture, User user)
	{
		return new EmbedProperties()
		{
			Fields =
			[
				new EmbedFieldProperties()
				{
					Name = Resources.GetResource(_ => LoggingResource.Header_UserJoined, culture),
					Value = Resources.GetResource(_ => LoggingResource.Body_UserJoined, culture)
						.Format(user.EmbedUser()),
					Inline = false
				},
				new EmbedFieldProperties()
				{
					Name = Resources.GetResource(_ => LoggingResource.Header_UserJoined_Age, culture),
					Value = user.CreatedAt.ToHumanFriendlyString(culture),
					Inline = false
				}
			]
		};
	}

	public Task LogUserLeft(ulong guildId, User user)
	{
		var culture = GetLoggingCulture(guildId);
		return LogDefault(guildId, [UserLeftEmbed(culture, user)]);
	}

	

	private static EmbedProperties UserLeftEmbed(string? culture, User user)
	{
		return new EmbedProperties()
		{
			Fields =
			[
				new EmbedFieldProperties()
				{
					Name = Resources.GetResource(_ => LoggingResource.Header_UserLeft, culture),
					Value = Resources.GetResource(_ => LoggingResource.Body_UserLeft, culture)
						.Format(user.EmbedUser()),
					Inline = false
				}
			]
		};
	}
}