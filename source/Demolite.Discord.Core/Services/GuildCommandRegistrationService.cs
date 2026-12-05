using Demolite.Discord.Core.Configuration;
using Demolite.Discord.Core.Interfaces;
using Serilog;

namespace Demolite.Discord.Core.Services;

public sealed class GuildCommandRegistrationService(
	Dictionary<ulong, GuildConfig> guildConfigs,
	IEnumerable<IGuildCommandProvider> providers,
	IGuildCommandRepository repository) : IGuildCommandRegistrationService
{
	/// <summary>
	/// Collects the commands of all features for the configured guild and replaces the bot's commands with them.
	/// Unknown guilds are skipped. A failed replacement is written to the console.
	/// </summary>
	public async Task RegisterAsync(ulong guildId)
	{
		if (!guildConfigs.TryGetValue(guildId, out var guild))
			return;

		var commands = providers.SelectMany(provider => provider.CommandsFor(guild)).ToList();
		var result = await repository.ReplaceAsync(guildId, commands);

		if (!result.IsSuccess)
			Log.Error("Could not register slash commands in guild {Guild}: {Reason}", guild.Name, result.Error!.Message);
	}
}
