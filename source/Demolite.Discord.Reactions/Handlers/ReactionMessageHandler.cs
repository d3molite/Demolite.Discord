using Demolite.Discord.Reactions.Interfaces;
using NetCord.Gateway;
using NetCord.Hosting.Gateway;

namespace Demolite.Discord.Reactions.Handlers;

public sealed class ReactionMessageHandler(IReactionService reactionService) : IMessageCreateGatewayHandler
{
	/// <summary>
	/// Passes guild messages from users to the reactions. Messages from bots and direct messages are ignored.
	/// </summary>
	public async ValueTask HandleAsync(Message message)
	{
		if (message.Author.IsBot || message.GuildId is not { } guildId)
			return;

		await reactionService.ReactAsync(guildId, message.ChannelId, message.Id, message.Content);
	}
}
