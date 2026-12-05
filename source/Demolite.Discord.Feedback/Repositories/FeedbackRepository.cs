using Demolite.Core.Models;
using Demolite.Discord.Feedback.Interfaces;
using NetCord.Rest;

namespace Demolite.Discord.Feedback.Repositories;

public sealed class FeedbackRepository(RestClient restClient) : IFeedbackRepository
{
	/// <summary>
	/// Posts the message without waiting on Discord's rate limit. Fails when Discord rejects or limits the request.
	/// </summary>
	public async Task<Result> PostAsync(ulong channelId, MessageProperties message)
	{
		try
		{
			var properties = new RestRequestProperties { RateLimitHandling = RestRateLimitHandling.NoRetry };
			await restClient.SendMessageAsync(channelId, message, properties);
			return Result.Success();
		}
		catch (RestRateLimitedException exception)
		{
			return Result.Failure(new Error("Discord.RateLimited", exception.Message, exception));
		}
		catch (RestException exception)
		{
			return Result.Failure(new Error("Discord.Rejected", exception.Message, exception));
		}
	}
}
