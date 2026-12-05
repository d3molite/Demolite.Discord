using Demolite.Core.Models;
using NetCord.Rest;

namespace Demolite.Discord.Images.Interfaces;

public interface IChannelMessageRepository
{
	/// <summary>
	/// Loads the newest messages of the channel, newest first.
	/// </summary>
	public Task<Result<IReadOnlyList<RestMessage>>> GetLatestMessagesAsync(ulong channelId, int count);

	/// <summary>
	/// Deletes the message from the channel.
	/// </summary>
	public Task<Result> DeleteMessageAsync(ulong channelId, ulong messageId);
}
