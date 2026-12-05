using Demolite.Discord.Logging.Interfaces;
using NetCord.Rest;

namespace Demolite.Discord.Logging.Repositories;

public sealed class LogChannelRepository(RestClient restClient) : ILogChannelRepository
{
	/// <summary>
	/// Posts the message to the channel.
	/// </summary>
	public async Task SendMessageAsync(ulong channelId, MessageProperties message)
		=> await restClient.SendMessageAsync(channelId, message);
}
