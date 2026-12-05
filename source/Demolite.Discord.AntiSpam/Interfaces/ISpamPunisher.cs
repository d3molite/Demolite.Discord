using NetCord;
using NetCord.Gateway;

namespace Demolite.Discord.AntiSpam.Interfaces;

public interface ISpamPunisher
{
	/// <summary>
	/// Deletes the spam messages of the user and logs failures.
	/// </summary>
	Task DeleteMessagesAsync(ulong guildId, User user, IEnumerable<Message> messages);

	/// <summary>
	/// Times out the user and logs the timeout or its failure.
	/// </summary>
	Task TimeOutAsync(ulong guildId, User user);
}
