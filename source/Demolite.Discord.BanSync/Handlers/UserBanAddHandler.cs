using Demolite.Discord.BanSync.Interfaces;
using NetCord.Gateway;
using NetCord.Hosting.Gateway;

namespace Demolite.Discord.BanSync.Handlers;

public class UserBanAddHandler(IBanSyncService banSync) : IGuildBanAddGatewayHandler
{
	public async ValueTask HandleAsync(GuildBanEventArgs arg) => await banSync.HandleBanAsync(arg.GuildId, arg.User);
}
