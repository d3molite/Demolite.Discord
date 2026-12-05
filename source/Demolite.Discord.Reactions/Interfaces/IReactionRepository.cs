using Demolite.Core.Models;

namespace Demolite.Discord.Reactions.Interfaces;

public interface IReactionRepository
{
	/// <summary>
	/// Adds the emoji as a reaction to the message.
	/// </summary>
	public Task<Result> AddEmojiAsync(ulong channelId, ulong messageId, string emoji);

	/// <summary>
	/// Answers the message with the text as a direct reply.
	/// </summary>
	public Task<Result> ReplyAsync(ulong channelId, ulong messageId, string text);
}
