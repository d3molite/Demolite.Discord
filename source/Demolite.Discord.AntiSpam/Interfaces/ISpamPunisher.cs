using NetCord;
using NetCord.Gateway;

namespace Demolite.Discord.AntiSpam.Interfaces;

public interface ISpamPunisher
{
	/// <summary>
	/// Deletes the messages.
	/// </summary>
	Task DeleteMessagesAsync(IEnumerable<Message> messages);

	/// <summary>
	/// Times out the user and logs it.
	/// </summary>
	Task TimeOutAsync(ulong guildId, User user);
}
