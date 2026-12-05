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
	/// Registers the logging service and the gateway handlers that log moderation events.
	/// </summary>
	public static void AddModerationLogging(this IServiceCollection collection)
	{
		collection.AddLogService();
		collection.AddGatewayHandler<MessageCreateHandler>();
		collection.AddGatewayHandler<MessageDeleteHandler>();
		collection.AddGatewayHandler<MessageDeleteBulkHandler>();
		collection.AddGatewayHandler<MessageEditHandler>();
		collection.AddGatewayHandler<UserJoinHandler>();
		collection.AddGatewayHandler<UserLeaveHandler>();
	}

	/// <summary>
	/// Registers only the logging service, for features that write log entries without logging moderation events.
	/// Can be called more than once.
	/// </summary>
	public static void AddLogService(this IServiceCollection collection)
	{
		collection.TryAddSingleton(TimeProvider.System);
		collection.TryAddSingleton<ILogMessageBuilder, LogMessageBuilder>();
		collection.TryAddSingleton<ILogChannelRepository, LogChannelRepository>();
		collection.TryAddSingleton<ChannelMessageCache>();
		collection.TryAddSingleton<ILoggingService, LoggingService>();
	}
}
