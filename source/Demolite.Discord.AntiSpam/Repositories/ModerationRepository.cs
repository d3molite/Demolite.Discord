using Demolite.Core.Models;
using Demolite.Discord.AntiSpam.Interfaces;
using NetCord.Rest;

namespace Demolite.Discord.AntiSpam.Repositories;

public sealed class ModerationRepository(RestClient restClient) : IModerationRepository
{
	private const int MaxBulkDeleteSize = 100;

	/// <summary>
	/// Times out the user in the guild until the given time. Fails when Discord rejects the request.
	/// </summary>
	public async Task<Result> TimeOutAsync(ulong guildId, ulong userId, DateTimeOffset until, string auditLogReason)
	{
		try
		{
			var properties = new RestRequestProperties { AuditLogReason = auditLogReason };
			await restClient.ModifyGuildUserAsync(guildId, userId, user => user.TimeOutUntil = until, properties);
			return Result.Success();
		}
		catch (RestException exception)
		{
			return Result.Failure(Rejected(exception));
		}
	}

	/// <summary>
	/// Deletes the messages in the channel, in bulk requests of up to 100 messages.
	/// Tries every request and fails with the first rejection by Discord.
	/// </summary>
	public async Task<Result> DeleteMessagesAsync(ulong channelId, IReadOnlyList<ulong> messageIds)
	{
		var result = Result.Success();

		foreach (var chunk in messageIds.Chunk(MaxBulkDeleteSize))
		{
			var chunkResult = await DeleteChunkAsync(channelId, chunk);

			if (result.IsSuccess && !chunkResult.IsSuccess)
				result = chunkResult;
		}

		return result;
	}

	private async Task<Result> DeleteChunkAsync(ulong channelId, ulong[] messageIds)
	{
		try
		{
			if (messageIds.Length == 1)
				await restClient.DeleteMessageAsync(channelId, messageIds[0]);
			else
				await restClient.DeleteMessagesAsync(channelId, messageIds);

			return Result.Success();
		}
		catch (RestException exception)
		{
			return Result.Failure(Rejected(exception));
		}
	}

	private static Error Rejected(RestException exception) => new("Discord.Rejected", exception.Message, exception);
}
