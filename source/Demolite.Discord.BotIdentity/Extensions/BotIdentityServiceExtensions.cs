using Demolite.Discord.BotIdentity.Handlers;
using Demolite.Discord.BotIdentity.Interfaces;
using Demolite.Discord.BotIdentity.Repositories;
using Demolite.Discord.BotIdentity.Services;
using Demolite.Discord.Logging.Extensions;
using Microsoft.Extensions.DependencyInjection;
using NetCord.Hosting.Gateway;

namespace Demolite.Discord.BotIdentity.Extensions;

public static class BotIdentityServiceExtensions
{
	/// <summary>
	/// Registers the services and the gateway handler of the bot identity feature, including the logging service.
	/// </summary>
	public static void AddBotIdentity(this IServiceCollection collection)
	{
		collection.AddLogService();
		collection.AddSingleton<INicknameRepository, NicknameRepository>();
		collection.AddSingleton<INicknameService, NicknameService>();
		collection.AddGatewayHandler<NicknameHandler>();
	}
}
