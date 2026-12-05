using Demolite.Core.Models;
using Demolite.Discord.Voice.Interfaces;
using NetCord.Rest;

namespace Demolite.Discord.Voice.Repositories;

public sealed class VoiceChannelRepository(RestClient restClient) : IVoiceChannelRepository
{
    /// <summary>
    /// Renames the channel without waiting on Discord's rate limit. Fails when Discord rejects or limits the request.
    /// </summary>
    public async Task<Result> RenameAsync(ulong channelId, string name)
    {
        try
        {
            var properties = new RestRequestProperties { RateLimitHandling = RestRateLimitHandling.NoRetry };
            await restClient.ModifyGuildChannelAsync(channelId, options => options.Name = name, properties);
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
