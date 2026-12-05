namespace Demolite.Discord.Reactions.Interfaces;

public interface IReactionService
{
	/// <summary>
	/// Reacts to the guild message when one of the guild's entries matches and passes its chance.
	/// </summary>
	public Task ReactAsync(ulong guildId, ulong channelId, ulong messageId, string content);
}
