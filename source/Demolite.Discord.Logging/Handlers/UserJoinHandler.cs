using Demolite.Discord.Logging.Interfaces;
using NetCord;
using NetCord.Hosting.Gateway;

namespace Demolite.Discord.Logging.Handlers;

public class UserJoinHandler(ILoggingService loggingService) : IGuildUserAddGatewayHandler
{
	public async ValueTask HandleAsync(GuildUser arg)
	{
		await loggingService.LogUserJoined(arg.GuildId, arg);
	}
}