using Demolite.Discord.Core.Extensions;
using Demolite.Discord.Logging.Extensions;
using Demolite.Discord.Logging.Resources;
using NetCord;
using NetCord.Rest;
using Serilog;

namespace Demolite.Discord.Logging.Services;

public partial class LoggingService
{
	public async Task LogUserBanned(ulong guildId, User user, RestGuild? syncGuild = null)
	{
		var culture = GetLoggingCulture(guildId);
		await LogCritical(guildId, [UserBannedEmbed(culture, user, syncGuild)]);
	}

	private EmbedProperties UserBannedEmbed(string? culture, User user, RestGuild? syncGuild = null)
	{
		List<EmbedFieldProperties> fields =
		[
			new()
			{
				Name = Resources.GetResource(_ => LoggingResource.Header_UserBanned, culture),
				Value = Resources.GetResource(_ => LoggingResource.Body_UserBanned, culture)
					.Format(user.EmbedUser()),
				Inline = false
			}
		];
		
		if (syncGuild != null)
			fields.Add(new EmbedFieldProperties()
			{
				Name = Resources.GetResource(_ => LoggingResource.Header_UserBanned_Sync, culture),
				Value = Resources.GetResource(_ => LoggingResource.Body_UserBanned_Sync, culture).Format(syncGuild.Name),
				Inline = false,
			});
		
		return new EmbedProperties
		{
			Fields = fields.ToArray(),
			Color = new Color(0xFF0000)
		};
	}
	

	public async Task LogUserUnbanned(ulong guildId, User user, RestGuild? syncGuild = null)
	{
		var culture = GetLoggingCulture(guildId);
		await LogCritical(guildId, [UserUnbannedEmbed(culture, user, syncGuild)]);
	}
	
	private EmbedProperties UserUnbannedEmbed(string? culture, User user, RestGuild? syncGuild = null)
	{
		List<EmbedFieldProperties> fields =
		[
			new()
			{
				Name = Resources.GetResource(_ => LoggingResource.Header_UserUnbanned, culture),
				Value = Resources.GetResource(_ => LoggingResource.Body_UserUnbanned, culture)
					.Format(user.EmbedUser()),
				Inline = false
			}
		];
		
		if (syncGuild != null)
			fields.Add(new EmbedFieldProperties()
			{
				Name = Resources.GetResource(_ => LoggingResource.Header_UserBanned_Sync, culture),
				Value = Resources.GetResource(_ => LoggingResource.Body_UserBanned_Sync, culture).Format(syncGuild.Name),
				Inline = false
			});
		
		return new EmbedProperties
		{
			Fields = fields.ToArray(),
			Color = new Color(0xFF0000)
		};
	}
	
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

		return LogCritical(guildId, [FailureEmbed(
			Resources.GetResource(_ => LoggingResource.Header_TimeoutFailed, culture),
			Resources.GetResource(_ => LoggingResource.Body_TimeoutFailed, culture).Format(user.EmbedUser(), reason))]);
	}

	/// <summary>
	/// Logs in the critical log channel that spam messages of the user in the channel could not be deleted, with the reason.
	/// </summary>
	public Task LogSpamDeletionFailed(ulong guildId, User user, ulong channelId, string reason)
	{
		var culture = GetLoggingCulture(guildId);

		return LogCritical(guildId, [FailureEmbed(
			Resources.GetResource(_ => LoggingResource.Header_SpamDeletionFailed, culture),
			Resources.GetResource(_ => LoggingResource.Body_SpamDeletionFailed, culture)
				.Format(user.EmbedUser(), channelId, reason))]);
	}

	/// <summary>
	/// Creates a red embed with a single field for a failure entry.
	/// </summary>
	private static EmbedProperties FailureEmbed(string header, string body)
		=> new()
		{
			Fields = [new EmbedFieldProperties { Name = header, Value = body, Inline = false }],
			Color = new Color(0xFF0000)
		};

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