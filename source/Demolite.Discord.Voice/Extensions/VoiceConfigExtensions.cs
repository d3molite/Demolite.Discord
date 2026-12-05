using Demolite.Discord.Core.Configuration;

namespace Demolite.Discord.Voice.Extensions;

public static class VoiceConfigExtensions
{
    /// <summary>
    /// Reads the trigger channel of the guild. Returns false when the guild has none configured.
    /// </summary>
    public static bool TryGetTriggerChannelId(
        this Dictionary<ulong, GuildConfig> guildConfigs, ulong guildId, out ulong triggerChannelId)
    {
        triggerChannelId = guildConfigs.GetValueOrDefault(guildId)?.ToolsConfig?.VoiceChannelCreateId ?? 0;
        return triggerChannelId != 0;
    }

    /// <summary>
    /// Tells whether renaming created voice channels is enabled for the guild.
    /// </summary>
    public static bool IsVoiceChannelRenameAllowed(this Dictionary<ulong, GuildConfig> guildConfigs, ulong guildId)
        => guildConfigs.GetValueOrDefault(guildId)?.ToolsConfig?.VoiceChannelRenameAllowed == true;

    /// <summary>
    /// Returns the delay after which an empty created voice channel of the guild is deleted.
    /// </summary>
    public static TimeSpan GetVoiceChannelDeleteDelay(this Dictionary<ulong, GuildConfig> guildConfigs, ulong guildId)
    {
        var toolsConfig = guildConfigs.GetValueOrDefault(guildId)?.ToolsConfig ?? new ToolsConfig();
        return TimeSpan.FromSeconds(toolsConfig.VoiceChannelDeleteDelaySeconds);
    }
}
