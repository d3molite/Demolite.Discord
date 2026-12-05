namespace Demolite.Discord.BotIdentity.Interfaces;

public interface INicknameService
{
	/// <summary>
	/// Sets the configured nickname in every configured guild, or resets it where none is configured. Logs failures.
	/// </summary>
	Task ApplyNicknamesAsync();
}
