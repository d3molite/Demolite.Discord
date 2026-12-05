using Demolite.Discord.Core.Configuration;
using Demolite.Discord.Reactions.Extensions;
using Microsoft.Extensions.Hosting;
using Serilog;

namespace Demolite.Discord.Reactions.Handlers;

public sealed class ReactionConfigCheck(GuildConfig[] guildConfigs) : IHostedService
{
	/// <summary>
	/// Writes a console warning for every reaction entry without a reply text and without an emoji.
	/// </summary>
	public Task StartAsync(CancellationToken cancellationToken)
	{
		foreach (var guild in guildConfigs)
		foreach (var entry in guild.Reactions.Where(entry => !entry.HasReaction()))
			Log.Warning("Reaction entry {Trigger} in guild {Guild} has no reply and no emoji and is ignored", entry.Trigger, guild.Name);

		return Task.CompletedTask;
	}

	/// <summary>
	/// Nothing to stop.
	/// </summary>
	public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
