using Demolite.Discord.Core.Configuration;
using NetCord.Rest;

namespace Demolite.Discord.Core.Interfaces;

public interface IGuildCommandProvider
{
	/// <summary>
	/// Returns the slash commands the feature needs in the guild, in the guild's language.
	/// </summary>
	public IEnumerable<ApplicationCommandProperties> CommandsFor(GuildConfig guild);
}
