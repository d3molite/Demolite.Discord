using Demolite.Discord.Core.Handlers;
using Demolite.Discord.Core.Interfaces;
using Demolite.Discord.Core.Repositories;
using Demolite.Discord.Core.Services;
using Microsoft.Extensions.DependencyInjection;
using NetCord.Hosting.Gateway;

namespace Demolite.Discord.Core.Extensions;

public static class GuildCommandServiceExtensions
{
	/// <summary>
	/// Adds the feature's slash command provider and the shared registration. The registration is added only once.
	/// </summary>
	public static void AddGuildCommands<TProvider>(this IServiceCollection collection)
		where TProvider : class, IGuildCommandProvider
	{
		collection.AddSingleton<IGuildCommandProvider, TProvider>();

		if (collection.Any(service => service.ServiceType == typeof(IGuildCommandRegistrationService)))
			return;

		collection.AddSingleton<IGuildCommandRepository, GuildCommandRepository>();
		collection.AddSingleton<IGuildCommandRegistrationService, GuildCommandRegistrationService>();
		collection.AddGatewayHandler<GuildCommandRegistrationHandler>();
	}
}
