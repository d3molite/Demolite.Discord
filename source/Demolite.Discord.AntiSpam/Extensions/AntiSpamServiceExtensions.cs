using Demolite.Discord.AntiSpam.Handlers;
using Demolite.Discord.AntiSpam.Helpers;
using Demolite.Discord.AntiSpam.Interfaces;
using Demolite.Discord.AntiSpam.Repositories;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using NetCord.Hosting.Gateway;

namespace Demolite.Discord.AntiSpam.Extensions;

public static class AntiSpamServiceExtensions
{
	/// <summary>
	/// Registers the services and the gateway handler of the anti-spam feature. Requires the logging feature.
	/// </summary>
	public static void AddAntiSpam(this IServiceCollection collection)
	{
		collection.TryAddSingleton(TimeProvider.System);
		collection.AddSingleton<IModerationRepository, ModerationRepository>();
		collection.AddSingleton<ISpamPunisher, SpamPunisher>();
		collection.AddSingleton<AntiSpamHelper>();
		collection.AddGatewayHandler<AntiSpamHandler>();
	}
}
