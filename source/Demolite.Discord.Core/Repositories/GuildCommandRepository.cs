using Demolite.Core.Models;
using Demolite.Discord.Core.Interfaces;
using NetCord.Gateway;
using NetCord.Rest;

namespace Demolite.Discord.Core.Repositories;

public sealed class GuildCommandRepository(GatewayClient client) : IGuildCommandRepository
{
	/// <summary>
	/// Replaces all of the bot's slash commands in the guild with the commands in one request.
	/// Fails when Discord rejects the request.
	/// </summary>
	public async Task<Result> ReplaceAsync(ulong guildId, IReadOnlyList<ApplicationCommandProperties> commands)
	{
		try
		{
			await client.Rest.BulkOverwriteGuildApplicationCommandsAsync(client.Id, guildId, commands);
			return Result.Success();
		}
		catch (RestException exception)
		{
			return Result.Failure(new Error("Discord.Rejected", exception.Message, exception));
		}
	}
}
