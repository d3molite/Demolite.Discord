using Demolite.Discord.Core.Configuration;
using Demolite.Discord.Reactions.Handlers;
using Demolite.Discord.Reactions.Interfaces;
using Demolite.Discord.Reactions.Repositories;
using Demolite.Discord.Reactions.Services;
using Microsoft.Extensions.DependencyInjection;
using NetCord.Hosting.Gateway;

namespace Demolite.Discord.Reactions.Extensions;

public static class ReactionServiceExtensions
{
	/// <summary>
	/// Registers the services and handlers of the reactions feature. The host needs the message content intent.
	/// </summary>
	public static void AddReactions(this IServiceCollection collection)
	{
		collection.AddSingleton<IReactionRepository, ReactionRepository>();
		collection.AddSingleton<IReactionService>(services => new ReactionService(
			services.GetRequiredService<Dictionary<ulong, GuildConfig>>(),
			services.GetRequiredService<IReactionRepository>(),
			Random.Shared));
		collection.AddGatewayHandler<ReactionMessageHandler>();
		collection.AddHostedService<ReactionConfigCheck>();
	}
}
