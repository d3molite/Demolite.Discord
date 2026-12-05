using Demolite.Discord.BanSync.Handlers;
using Demolite.Discord.BanSync.Interfaces;
using Demolite.Discord.BanSync.Repositories;
using Demolite.Discord.BanSync.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using NetCord.Hosting.Gateway;

namespace Demolite.Discord.BanSync.Extensions;

public static class BanSyncServiceExtensions
{
	/// <summary>
	/// Registers the services and gateway handlers of the ban sync feature. Requires the logging feature.
	/// </summary>
	public static void AddBanSync(this IServiceCollection collection)
	{
		collection.TryAddSingleton(TimeProvider.System);
		collection.AddSingleton<IBanRepository, BanRepository>();
		collection.AddSingleton<IBanSyncService, BanSyncService>();
		collection.AddGatewayHandler<UserBanAddHandler>();
		collection.AddGatewayHandler<UserBanRemoveHandler>();
	}
}
