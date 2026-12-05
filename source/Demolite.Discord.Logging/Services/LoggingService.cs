using System.Resources;
using Demolite.Discord.Core.Configuration;
using Demolite.Discord.Core.Extensions;
using Demolite.Discord.Logging.Cache;
using Demolite.Discord.Logging.Interfaces;
using Demolite.Discord.Logging.Resources;
using NetCord.Rest;

namespace Demolite.Discord.Logging.Services;

public partial class LoggingService(
	Dictionary<ulong, GuildConfig> guildConfigs,
	ChannelMessageCache cache,
	ILogMessageBuilder messageBuilder,
	ILogChannelRepository logChannels
) : ILoggingService
{
	private static ResourceManager Resources => LoggingResource.ResourceManager;

	public Task LogDefault(ulong guildId, EmbedProperties[] embed)
		=> SendLogAsync(guildId, false, embed);

	public Task LogCritical(ulong guildId, EmbedProperties[] embed)
		=> SendLogAsync(guildId, true, embed);

	/// <summary>
	/// Builds the log messages for the embeds and posts them to the default or critical log channel of the guild.
	/// Guilds without log channels are skipped.
	/// </summary>
	private async Task SendLogAsync(ulong guildId, bool isCritical, EmbedProperties[] embeds)
	{
		if (guildConfigs.GetValueOrDefault(guildId)?.GuardConfig is not { } guardConfig)
			return;

		var channelId = isCritical ? guardConfig.LogCritical : guardConfig.LogDefault;
		var culture = GetLoggingCulture(guildId);

		foreach (var message in embeds.SelectMany(embed => messageBuilder.Build(embed, culture)))
			await logChannels.SendMessageAsync(channelId, message);
	}

	private string? GetLoggingCulture(ulong guildId) => guildConfigs.GetLoggingCulture(guildId);
}
