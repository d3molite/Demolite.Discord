using Demolite.Core.Models;
using Demolite.Discord.BotIdentity.Interfaces;
using NetCord.Rest;

namespace Demolite.Discord.BotIdentity.Repositories;

public sealed class NicknameRepository(RestClient restClient) : INicknameRepository
{
	/// <summary>
	/// Sets the bot's nickname in the guild. Fails when Discord rejects the request.
	/// </summary>
	public Task<Result> SetNicknameAsync(ulong guildId, string nickname) => ModifyNicknameAsync(guildId, nickname);

	/// <summary>
	/// Removes the bot's nickname in the guild, so it shows its username. Fails when Discord rejects the request.
	/// </summary>
	public Task<Result> ResetNicknameAsync(ulong guildId) => ModifyNicknameAsync(guildId, null);

	private async Task<Result> ModifyNicknameAsync(ulong guildId, string? nickname)
	{
		try
		{
			await restClient.ModifyCurrentGuildUserAsync(guildId, options => options.Nickname = nickname);
			return Result.Success();
		}
		catch (RestException exception)
		{
			return Result.Failure(new Error("Discord.Rejected", exception.Message, exception));
		}
	}
}
