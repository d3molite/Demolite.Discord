using Demolite.Discord.Logging.Interfaces;
using NetCord.Gateway;
using NetCord.Hosting.Gateway;

namespace Demolite.Discord.Logging.Handlers;

public class MessageEditHandler(ILoggingService loggingService) : IMessageUpdateGatewayHandler
{
	public async ValueTask HandleAsync(Message arg)
	{
		if (arg.GuildId is null || string.IsNullOrWhiteSpace(arg.Content))
			return;
		
		await loggingService.LogMessageUpdated(arg);
	}
}