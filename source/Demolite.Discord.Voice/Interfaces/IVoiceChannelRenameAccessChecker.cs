namespace Demolite.Discord.Voice.Interfaces;

public interface IVoiceChannelRenameAccessChecker
{
    /// <summary>
    /// Tells whether the user may rename the channel: renaming is allowed in the guild, the channel was created by the bot and the user is in it.
    /// </summary>
    bool CanRename(ulong guildId, ulong channelId, ulong userId);
}
