using Demolite.Core.Models;

namespace Demolite.Discord.Voice.Interfaces;

public interface IVoiceChannelRepository
{
    /// <summary>
    /// Renames the channel without waiting on Discord's rate limit. Fails when Discord rejects or limits the request.
    /// </summary>
    Task<Result> RenameAsync(ulong channelId, string name);
}
