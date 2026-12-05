using Demolite.Core.Models;
using NetCord.Rest;

namespace Demolite.Discord.Core.Interfaces;

public interface IGuildCommandRepository
{
	/// <summary>
	/// Replaces all of the bot's slash commands in the guild with the commands in one request.
	/// </summary>
	public Task<Result> ReplaceAsync(ulong guildId, IReadOnlyList<ApplicationCommandProperties> commands);
}
