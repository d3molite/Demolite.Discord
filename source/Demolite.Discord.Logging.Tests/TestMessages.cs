using NetCord.Gateway;
using NetCord.JsonModels;
using NetCord.Rest;

namespace Demolite.Discord.Logging.Tests;

internal static class TestMessages
{
	private static readonly RestClient RestClient = new();

	/// <summary>
	/// Creates a guild message with the given ids and text, written by a user with the given name.
	/// </summary>
	public static Message Create(ulong guildId, ulong channelId, ulong messageId, string content, string authorName = "Author")
		=> new(
			new JsonMessage
			{
				Id = messageId,
				ChannelId = channelId,
				GuildId = guildId,
				Content = content,
				Author = new JsonUser { Id = 500, Username = authorName },
				Attachments = [],
				Embeds = [],
				MentionedUsers = [],
				MentionedRoleIds = []
			},
			null,
			null,
			RestClient);
}
