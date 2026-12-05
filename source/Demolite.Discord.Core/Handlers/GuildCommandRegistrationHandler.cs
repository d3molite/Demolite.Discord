using Demolite.Discord.Core.Interfaces;
using NetCord.Gateway;
using NetCord.Hosting.Gateway;

namespace Demolite.Discord.Core.Handlers;

public sealed class GuildCommandRegistrationHandler(IGuildCommandRegistrationService registration) : IGuildCreateGatewayHandler
{
	/// <summary>
	/// Registers the slash commands of all features when the bot connects to a guild.
	/// </summary>
	public async ValueTask HandleAsync(GuildCreateEventArgs arg) => await registration.RegisterAsync(arg.GuildId);
}
