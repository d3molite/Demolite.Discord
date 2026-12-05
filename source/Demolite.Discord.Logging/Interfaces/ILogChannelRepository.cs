using NetCord.Rest;

namespace Demolite.Discord.Logging.Interfaces;

public interface ILogChannelRepository
{
	/// <summary>
	/// Posts the message to the channel.
	/// </summary>
	Task SendMessageAsync(ulong channelId, MessageProperties message);
}
