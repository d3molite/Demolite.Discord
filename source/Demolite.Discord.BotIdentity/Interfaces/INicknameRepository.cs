using Demolite.Core.Models;

namespace Demolite.Discord.BotIdentity.Interfaces;

public interface INicknameRepository
{
	/// <summary>
	/// Sets the bot's nickname in the guild. Fails when Discord rejects the request.
	/// </summary>
	Task<Result> SetNicknameAsync(ulong guildId, string nickname);

	/// <summary>
	/// Removes the bot's nickname in the guild, so it shows its username. Fails when Discord rejects the request.
	/// </summary>
	Task<Result> ResetNicknameAsync(ulong guildId);
}
