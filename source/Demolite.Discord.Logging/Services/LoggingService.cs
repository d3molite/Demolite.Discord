using System.Resources;
using Demolite.Discord.Core.Configuration;
using Demolite.Discord.Core.Extensions;
using Demolite.Discord.Logging.Cache;
using Demolite.Discord.Logging.Interfaces;
using Demolite.Discord.Logging.Resources;
using NetCord;
using NetCord.Gateway;
using NetCord.JsonModels;
using NetCord.Rest;
using Serilog;

namespace Demolite.Discord.Logging.Services;

public partial class LoggingService(
	RestClient restClient,
	GatewayClient gatewayClient,
	Dictionary<ulong, GuildConfig> guildConfigs,
	ChannelMessageCache cache,
	ILogMessageBuilder messageBuilder
) : ILoggingService
{
	private static ResourceManager Resources => LoggingResource.ResourceManager;

	public Task LogDefault(ulong guildId, EmbedProperties[] embed)
		=> SendLogAsync(guildId, false, embed);

	public Task LogCritical(ulong guildId, EmbedProperties[] embed)
		=> SendLogAsync(guildId, true, embed);

	/// <summary>
	/// Builds the log messages for the embeds and posts them to the default or critical log channel of the guild.
	/// </summary>
	private async Task SendLogAsync(ulong guildId, bool isCritical, EmbedProperties[] embeds)
	{
		var channelId = GetLoggingChannelId(guildId, isCritical);
		var channel = await restClient.GetChannelAsync(channelId);

		if (channel is not TextChannel textChannel)
		{
			Log.Error("Logging channel with id '{ChannelId}' is not a text channel", channelId);
			return;
		}

		var culture = GetLoggingCulture(guildId);

		foreach (var message in embeds.SelectMany(embed => messageBuilder.Build(embed, culture)))
			await textChannel.SendMessageAsync(message);
	}

	private ulong GetLoggingChannelId(ulong guildId, bool isCritical)
	{
		if (!guildConfigs.TryGetValue(guildId, out var guildConfig))
			throw new KeyNotFoundException($"The specified guild id '{guildId}' was not found.");

		return isCritical ? guildConfig.GuardConfig!.LogCritical : guildConfig.GuardConfig!.LogDefault;
	}

	private string? GetLoggingCulture(ulong guildId)
	{
		if (!guildConfigs.TryGetValue(guildId, out var guildConfig))
			throw new KeyNotFoundException($"The specified guild id '{guildId}' was not found.");

		return guildConfig.LoggingCulture;
	}
}