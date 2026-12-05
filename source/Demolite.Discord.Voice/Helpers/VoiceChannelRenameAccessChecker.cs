using Demolite.Discord.Core.Configuration;
using Demolite.Discord.Voice.Cache;
using Demolite.Discord.Voice.Extensions;
using Demolite.Discord.Voice.Interfaces;

namespace Demolite.Discord.Voice.Helpers;

public class VoiceChannelRenameAccessChecker(
    Dictionary<ulong, GuildConfig> guildConfigs,
    VoiceStateCache voiceStates,
    VoiceChannelCache createdChannels) : IVoiceChannelRenameAccessChecker
{
    /// <summary>
    /// Tells whether the user may rename the channel: renaming is allowed in the guild, the channel was created by the bot and the user is in it.
    /// </summary>
    public bool CanRename(ulong guildId, ulong channelId, ulong userId)
        => guildConfigs.IsVoiceChannelRenameAllowed(guildId)
           && createdChannels.Contains(channelId)
           && voiceStates.IsIn(userId, channelId);
}