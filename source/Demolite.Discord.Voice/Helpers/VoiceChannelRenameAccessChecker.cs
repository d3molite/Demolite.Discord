using Demolite.Discord.Core.Configuration;
using Demolite.Discord.Voice.Cache;
using Demolite.Discord.Voice.Extensions;

namespace Demolite.Discord.Voice.Helpers;

public class VoiceChannelRenameAccessChecker(
    Dictionary<ulong, GuildConfig> guildConfigs,
    VoiceStateCache voiceStates,
    VoiceChannelCache createdChannels)
{
    public bool CanRename(ulong guildId, ulong channelId, ulong userId)
        => guildConfigs.IsVoiceChannelRenameAllowed(guildId)
           && createdChannels.Contains(channelId)
           && voiceStates.IsIn(userId, channelId);
}