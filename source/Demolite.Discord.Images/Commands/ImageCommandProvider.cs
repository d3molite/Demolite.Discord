using Demolite.Discord.Core.Configuration;
using Demolite.Discord.Core.Interfaces;
using NetCord.Rest;

namespace Demolite.Discord.Images.Commands;

public sealed class ImageCommandProvider : IGuildCommandProvider
{
	/// <summary>
	/// Returns all image commands for the guild, in the guild's language.
	/// </summary>
	public IEnumerable<ApplicationCommandProperties> CommandsFor(GuildConfig guild)
		=> ImageCommandDefinitions.CreateAll(guild.LoggingCulture);
}
