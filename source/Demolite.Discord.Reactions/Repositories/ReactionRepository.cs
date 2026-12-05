using Demolite.Core.Models;
using Demolite.Discord.Reactions.Interfaces;
using NetCord.Rest;

namespace Demolite.Discord.Reactions.Repositories;

public sealed class ReactionRepository(RestClient restClient) : IReactionRepository
{
	private static readonly AllowedMentionsProperties OnlyRepliedAuthor = new()
	{
		Everyone = false,
		AllowedRoles = [],
		AllowedUsers = [],
		ReplyMention = true
	};

	/// <summary>
	/// Adds the emoji as a reaction to the message. Fails when Discord rejects the request.
	/// </summary>
	public Task<Result> AddEmojiAsync(ulong channelId, ulong messageId, string emoji)
		=> SendAsync(() => restClient.AddMessageReactionAsync(channelId, messageId, ReactionEmoji.Parse(emoji)));

	/// <summary>
	/// Answers the message as a direct reply. Only the author of the message is notified.
	/// Fails when Discord rejects the request.
	/// </summary>
	public Task<Result> ReplyAsync(ulong channelId, ulong messageId, string text)
		=> SendAsync(() => restClient.SendMessageAsync(channelId, new MessageProperties
		{
			Content = text,
			MessageReference = MessageReferenceProperties.Reply(messageId),
			AllowedMentions = OnlyRepliedAuthor
		}));

	private static async Task<Result> SendAsync(Func<Task> request)
	{
		try
		{
			await request();
			return Result.Success();
		}
		catch (RestException exception)
		{
			return Result.Failure(new Error("Discord.Rejected", exception.Message, exception));
		}
	}
}
