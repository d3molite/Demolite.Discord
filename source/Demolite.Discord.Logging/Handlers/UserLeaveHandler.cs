using Demolite.Discord.Logging.Interfaces;
using NetCord.Gateway;
using NetCord.Hosting.Gateway;

namespace Demolite.Discord.Logging.Handlers;

public class UserLeaveHandler(ILoggingService loggingService) : IGuildUserRemoveGatewayHandler
{
	public async ValueTask HandleAsync(GuildUserRemoveEventArgs arg)
	{
		await loggingService.LogUserLeft(arg.GuildId, arg.User);
	}
}