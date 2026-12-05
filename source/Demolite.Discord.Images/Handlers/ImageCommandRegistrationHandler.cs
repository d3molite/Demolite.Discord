using Demolite.Discord.Core.Configuration;
using Demolite.Discord.Images.Commands;
using NetCord.Gateway;
using NetCord.Hosting.Gateway;

namespace Demolite.Discord.Images.Handlers;

public sealed class ImageCommandRegistrationHandler(
	GatewayClient client,
	Dictionary<ulong, GuildConfig> guildConfigs) : IGuildCreateGatewayHandler
{
	/// <summary>
	/// Adds or updates all image commands in every configured guild, in the guild's language.
	/// </summary>
	public async ValueTask HandleAsync(GuildCreateEventArgs arg)
	{
		if (!guildConfigs.TryGetValue(arg.GuildId, out var config))
			return;

		foreach (var command in ImageCommandDefinitions.CreateAll(config.LoggingCulture))
			await client.Rest.CreateGuildApplicationCommandAsync(client.Id, config.Id, command);
	}
}
