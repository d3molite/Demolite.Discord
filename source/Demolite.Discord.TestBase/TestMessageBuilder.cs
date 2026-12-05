using NetCord;
using NetCord.Gateway;
using NetCord.JsonModels;
using NetCord.Rest;

namespace Demolite.Discord.TestBase;

public sealed class TestMessageBuilder
{
	private static readonly RestClient RestClient = new();

	private readonly List<JsonAttachment> _attachments = [];
	private readonly List<JsonEmbed> _embeds = [];
	private readonly List<JsonMessageSticker> _stickers = [];

	private ulong _guildId = 1;
	private ulong _channelId = 55;
	private ulong _messageId = 99;
	private ulong _authorId = 500;
	private ulong? _applicationId;
	private string _authorName = "Author";
	private string _content = string.Empty;

	/// <summary>
	/// Sets the guild the message is posted in.
	/// </summary>
	public TestMessageBuilder InGuild(ulong guildId)
	{
		_guildId = guildId;
		return this;
	}

	/// <summary>
	/// Sets the channel the message is posted in.
	/// </summary>
	public TestMessageBuilder InChannel(ulong channelId)
	{
		_channelId = channelId;
		return this;
	}

	/// <summary>
	/// Sets the id of the message.
	/// </summary>
	public TestMessageBuilder WithId(ulong messageId)
	{
		_messageId = messageId;
		return this;
	}

	/// <summary>
	/// Sets the id and name of the author.
	/// </summary>
	public TestMessageBuilder ByAuthor(ulong authorId, string authorName = "Author")
	{
		_authorId = authorId;
		_authorName = authorName;
		return this;
	}

	/// <summary>
	/// Marks the message as the response of the application to a slash command.
	/// </summary>
	public TestMessageBuilder AsCommandResponseOf(ulong applicationId)
	{
		_applicationId = applicationId;
		return this;
	}

	/// <summary>
	/// Sets the text of the message.
	/// </summary>
	public TestMessageBuilder WithContent(string content)
	{
		_content = content;
		return this;
	}

	/// <summary>
	/// Adds an attachment with the file name and size in bytes.
	/// </summary>
	public TestMessageBuilder WithAttachment(string fileName, int size)
		=> WithAttachment(fileName, size, string.Empty);

	/// <summary>
	/// Adds an attachment with the file name, size in bytes and download URL.
	/// </summary>
	public TestMessageBuilder WithAttachment(string fileName, int size, string url)
	{
		_attachments.Add(new JsonAttachment
		{
			Id = (ulong)_attachments.Count + 1,
			FileName = fileName,
			Size = size,
			Url = url,
			ProxyUrl = string.Empty
		});
		return this;
	}

	/// <summary>
	/// Adds an embed that shows an image with the URL.
	/// </summary>
	public TestMessageBuilder WithEmbedImage(string url)
	{
		_embeds.Add(new JsonEmbed { Image = new JsonEmbedImage { Url = url } });
		return this;
	}

	/// <summary>
	/// Adds an embed that shows a thumbnail with the URL.
	/// </summary>
	public TestMessageBuilder WithEmbedThumbnail(string url)
	{
		_embeds.Add(new JsonEmbed { Thumbnail = new JsonEmbedThumbnail { Url = url } });
		return this;
	}

	/// <summary>
	/// Adds a sticker with the id.
	/// </summary>
	public TestMessageBuilder WithSticker(ulong stickerId)
	{
		_stickers.Add(new JsonMessageSticker { Id = stickerId, Name = string.Empty });
		return this;
	}

	/// <summary>
	/// Creates the message from the values set so far.
	/// </summary>
	public Message Build()
		=> new(
			new JsonMessage
			{
				Id = _messageId,
				ChannelId = _channelId,
				GuildId = _guildId,
				Content = _content,
				Author = new JsonUser { Id = _authorId, Username = _authorName },
				Attachments = [.._attachments],
				Stickers = [.._stickers],
				Embeds = [.._embeds],
				MentionedUsers = [],
				MentionedRoleIds = [],
				ApplicationId = _applicationId,
				InteractionMetadata = _applicationId is null ? null : CommandMetadata()
			},
			null,
			null,
			RestClient);

	private JsonMessageInteractionMetadata CommandMetadata()
		=> new()
		{
			Id = _messageId + 1,
			Type = InteractionType.ApplicationCommand,
			User = new JsonUser { Id = _authorId, Username = _authorName },
			AuthorizingIntegrationOwners = new Dictionary<ApplicationIntegrationType, ulong>()
		};
}
