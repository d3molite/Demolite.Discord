using Demolite.Core.Models;
using Demolite.Discord.Images.Interfaces;
using NetCord.Rest;

namespace Demolite.Discord.Images.Repositories;

public sealed class ChannelMessageRepository(RestClient restClient) : IChannelMessageRepository
{
	/// <summary>
	/// Loads the newest messages of the channel, newest first. Fails when Discord rejects the request.
	/// </summary>
	public async Task<Result<IReadOnlyList<RestMessage>>> GetLatestMessagesAsync(ulong channelId, int count)
	{
		try
		{
			var messages = new List<RestMessage>(count);
			var pagination = new PaginationProperties<ulong> { BatchSize = count };

			await foreach (var message in restClient.GetMessagesAsync(channelId, pagination))
			{
				messages.Add(message);

				if (messages.Count == count)
					break;
			}

			return Result<IReadOnlyList<RestMessage>>.Success(messages);
		}
		catch (RestException exception)
		{
			return Result<IReadOnlyList<RestMessage>>.Failure(Rejected(exception));
		}
	}

	/// <summary>
	/// Deletes the message from the channel. Fails when Discord rejects the request.
	/// </summary>
	public async Task<Result> DeleteMessageAsync(ulong channelId, ulong messageId)
	{
		try
		{
			await restClient.DeleteMessageAsync(channelId, messageId);
			return Result.Success();
		}
		catch (RestException exception)
		{
			return Result.Failure(Rejected(exception));
		}
	}

	private static Error Rejected(RestException exception) => new("Discord.Rejected", exception.Message, exception);
}
