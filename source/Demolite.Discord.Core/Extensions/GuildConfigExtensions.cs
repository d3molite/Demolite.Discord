using Demolite.Discord.Core.Configuration;

namespace Demolite.Discord.Core.Extensions;

public static class GuildConfigExtensions
{
    public static string? GetLoggingCulture(this Dictionary<ulong, GuildConfig> guildConfigs, ulong guildId)
        => guildConfigs.GetValueOrDefault(guildId)?.LoggingCulture;
}