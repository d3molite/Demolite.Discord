using Demolite.Discord.BanSync.Handlers;
using Microsoft.Extensions.DependencyInjection;
using NetCord.Hosting.Gateway;

namespace Demolite.Discord.BanSync.Extensions;

public static class BanSyncServiceExtensions
{
	/// <summary>
	/// Registers the gateway handlers of the ban sync feature. Requires the logging feature.
	/// </summary>
	public static void AddBanSync(this IServiceCollection collection)
	{
		collection.AddGatewayHandler<UserBanAddHandler>();
		collection.AddGatewayHandler<UserBanRemoveHandler>();
	}
}
