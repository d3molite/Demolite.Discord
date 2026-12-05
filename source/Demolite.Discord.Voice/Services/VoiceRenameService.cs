using Demolite.Discord.Voice.Cache;
using Demolite.Discord.Voice.Helpers;
using Demolite.Discord.Voice.Interfaces;

namespace Demolite.Discord.Voice.Services;

public sealed class VoiceRenameService(
    IVoiceChannelRenameAccessChecker access,
    VoiceChannelCache createdChannels,
    IVoiceChannelRepository repository,
    TimeProvider timeProvider) : IVoiceRenameService
{
    private const int MaxRenamesPerWindow = 2;

    private static readonly TimeSpan RenameWindow = TimeSpan.FromMinutes(10);

    private readonly Lock _lock = new();
    private readonly Dictionary<ulong, List<DateTimeOffset>> _renames = [];

    /// <summary>
    /// Renames the channel to the entered name, keeping its number, and tells how it went.
    /// A channel is renamed at most twice in ten minutes. Failed renames do not count.
    /// </summary>
    public async Task<VoiceRenameOutcome> RenameAsync(ulong guildId, ulong channelId, ulong userId, string enteredName)
    {
        var name = enteredName.Trim();

        if (!access.CanRename(guildId, channelId, userId) || !createdChannels.TryGetNumber(channelId, out var number))
            return VoiceRenameOutcome.NotAllowed;

        if (name.Length == 0)
            return VoiceRenameOutcome.EmptyName;

        if (HasReachedLimit(channelId))
            return VoiceRenameOutcome.LimitReached;

        var result = await repository.RenameAsync(channelId, VoiceChannelName.Format(number, name));

        if (!result.IsSuccess)
            return VoiceRenameOutcome.Failed;

        RecordRename(channelId);
        return VoiceRenameOutcome.Renamed;
    }

    private bool HasReachedLimit(ulong channelId)
    {
        lock (_lock)
            return RecentRenames(channelId).Count >= MaxRenamesPerWindow;
    }

    private void RecordRename(ulong channelId)
    {
        lock (_lock)
            RecentRenames(channelId).Add(timeProvider.GetUtcNow());
    }

    /// <summary>
    /// Returns the renames of the channel within the window and forgets older ones. Must be called inside the lock.
    /// </summary>
    private List<DateTimeOffset> RecentRenames(ulong channelId)
    {
        if (!_renames.TryGetValue(channelId, out var renames))
            renames = _renames[channelId] = [];

        var windowStart = timeProvider.GetUtcNow() - RenameWindow;
        renames.RemoveAll(renamedAt => renamedAt <= windowStart);
        return renames;
    }
}
