using Demolite.Discord.BotIdentity.Interfaces;
using NetCord.Gateway;
using NetCord.Hosting.Gateway;

namespace Demolite.Discord.BotIdentity.Handlers;

public class NicknameHandler(INicknameService nicknames) : IReadyGatewayHandler
{
	public async ValueTask HandleAsync(ReadyEventArgs arg) => await nicknames.ApplyNicknamesAsync();
}
