namespace Demolite.Discord.Core.Interfaces;

public interface IGuildCommandRegistrationService
{
	/// <summary>
	/// Replaces the bot's slash commands in the configured guild with the commands of all features.
	/// </summary>
	public Task RegisterAsync(ulong guildId);
}
