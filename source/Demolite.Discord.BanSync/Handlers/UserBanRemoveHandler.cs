using Demolite.Discord.BanSync.Interfaces;
using NetCord.Gateway;
using NetCord.Hosting.Gateway;

namespace Demolite.Discord.BanSync.Handlers;

public class UserBanRemoveHandler(IBanSyncService banSync) : IGuildBanRemoveGatewayHandler
{
	public async ValueTask HandleAsync(GuildBanEventArgs arg) => await banSync.HandleUnbanAsync(arg.GuildId, arg.User);
}
