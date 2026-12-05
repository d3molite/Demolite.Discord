namespace Demolite.Discord.Voice.Interfaces;

public enum VoiceRenameOutcome
{
    Renamed,
    NotAllowed,
    EmptyName,
    LimitReached,
    Failed
}

public interface IVoiceRenameService
{
    /// <summary>
    /// Renames the channel to the entered name, keeping its number, and tells how it went.
    /// </summary>
    Task<VoiceRenameOutcome> RenameAsync(ulong guildId, ulong channelId, ulong userId, string enteredName);
}
