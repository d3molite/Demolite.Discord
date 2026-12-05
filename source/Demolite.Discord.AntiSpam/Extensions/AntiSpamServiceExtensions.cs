using Demolite.Discord.AntiSpam.Handlers;
using Microsoft.Extensions.DependencyInjection;
using NetCord.Hosting.Gateway;

namespace Demolite.Discord.AntiSpam.Extensions;

public static class AntiSpamServiceExtensions
{
	/// <summary>
	/// Registers the gateway handler of the anti-spam feature. Requires the logging feature.
	/// </summary>
	public static void AddAntiSpam(this IServiceCollection collection)
	{
		collection.AddGatewayHandler<AntiSpamHandler>();
	}
}
