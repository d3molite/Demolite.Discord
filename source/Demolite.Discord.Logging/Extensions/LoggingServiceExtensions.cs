using Demolite.Discord.Logging.Cache;
using Demolite.Discord.Logging.Handlers;
using Demolite.Discord.Logging.Interfaces;
using Demolite.Discord.Logging.Repositories;
using Demolite.Discord.Logging.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using NetCord.Hosting.Gateway;

namespace Demolite.Discord.Logging.Extensions;

public static class LoggingServiceExtensions
{
	/// <summary>
	/// Registers the logging service, the message cache and the gateway handlers of the logging feature.
	/// </summary>
	public static void AddModerationLogging(this IServiceCollection collection)
	{
		collection.TryAddSingleton(TimeProvider.System);
		collection.AddSingleton<ILogMessageBuilder, LogMessageBuilder>();
		collection.AddSingleton<ILogChannelRepository, LogChannelRepository>();
		collection.AddSingleton<ChannelMessageCache>();
		collection.AddGatewayHandler<MessageCreateHandler>();
		collection.AddSingleton<ILoggingService, LoggingService>();
		collection.AddGatewayHandler<MessageDeleteHandler>();
		collection.AddGatewayHandler<MessageDeleteBulkHandler>();
		collection.AddGatewayHandler<MessageEditHandler>();
		collection.AddGatewayHandler<UserJoinHandler>();
		collection.AddGatewayHandler<UserLeaveHandler>();
	}
}
