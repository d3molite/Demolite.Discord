using Demolite.Core.Models;
using Demolite.Discord.Images.Interfaces;
using Demolite.Discord.Images.Models;
using Demolite.Discord.Images.Services;
using Demolite.Discord.TestBase;
using NetCord.Rest;
using NSubstitute;

namespace Demolite.Discord.Images.Tests.Services;

[TestClass]
public class ImageFinderTests
{
	private const ulong ChannelId = 55;

	private IChannelMessageRepository _repository = null!;
	private ImageFinder _finder = null!;

	[TestInitialize]
	public void Initialize()
	{
		_repository = Substitute.For<IChannelMessageRepository>();
		_finder = new ImageFinder(_repository);
	}

	[TestMethod]
	public async Task FindAsync_AnyChannel_LoadsLastTenMessages()
	{
		ReturnsMessages();

		await _finder.FindAsync(ChannelId);

		await _repository.Received(1).GetLatestMessagesAsync(ChannelId, 10);
	}

	[TestMethod]
	public async Task FindAsync_ImageAttachment_ReturnsAttachmentUrlAndFormat()
	{
		ReturnsMessages(Message().WithAttachment("cat.png", 100, "https://cdn/cat.png?ex=1"));

		var result = await _finder.FindAsync(ChannelId);

		Assert.AreEqual(new ImageSource("https://cdn/cat.png?ex=1", "png"), result.Value);
	}

	[TestMethod]
	public async Task FindAsync_SeveralMessagesWithImages_ReturnsImageOfNewestMessage()
	{
		ReturnsMessages(
			Message().WithAttachment("new.gif", 100, "https://cdn/new.gif"),
			Message().WithAttachment("old.png", 100, "https://cdn/old.png"));

		var result = await _finder.FindAsync(ChannelId);

		Assert.AreEqual("https://cdn/new.gif", result.Value!.Url);
	}

	[TestMethod]
	public async Task FindAsync_FirstAttachmentIsNoImage_ReturnsLaterImageAttachment()
	{
		ReturnsMessages(Message()
			.WithAttachment("notes.txt", 100, "https://cdn/notes.txt")
			.WithAttachment("dog.jpg", 100, "https://cdn/dog.jpg"));

		var result = await _finder.FindAsync(ChannelId);

		Assert.AreEqual("https://cdn/dog.jpg", result.Value!.Url);
	}

	[TestMethod]
	public async Task FindAsync_AttachmentAndEmbedImage_ReturnsAttachmentFirst()
	{
		ReturnsMessages(Message()
			.WithEmbedImage("https://site/embed.png")
			.WithAttachment("file.webp", 100, "https://cdn/file.webp"));

		var result = await _finder.FindAsync(ChannelId);

		Assert.AreEqual(new ImageSource("https://cdn/file.webp", "webp"), result.Value);
	}

	[TestMethod]
	public async Task FindAsync_EmbedImage_ReturnsEmbedImageUrl()
	{
		ReturnsMessages(Message().WithEmbedImage("https://site/picture.JPEG?size=2"));

		var result = await _finder.FindAsync(ChannelId);

		Assert.AreEqual(new ImageSource("https://site/picture.JPEG?size=2", "jpeg"), result.Value);
	}

	[TestMethod]
	public async Task FindAsync_EmbedThumbnail_ReturnsThumbnailUrl()
	{
		ReturnsMessages(Message().WithEmbedThumbnail("https://site/link.bmp"));

		var result = await _finder.FindAsync(ChannelId);

		Assert.AreEqual(new ImageSource("https://site/link.bmp", "bmp"), result.Value);
	}

	[TestMethod]
	public async Task FindAsync_UnsupportedFormatsOnly_ReturnsNotFound()
	{
		ReturnsMessages(
			Message().WithAttachment("clip.mp4", 100, "https://cdn/clip.mp4"),
			Message().WithEmbedImage("https://site/image.svg"));

		var result = await _finder.FindAsync(ChannelId);

		Assert.AreEqual(IImageFinder.NotFoundCode, result.Error!.Code);
	}

	[TestMethod]
	public async Task FindAsync_NoMessages_ReturnsNotFound()
	{
		ReturnsMessages();

		var result = await _finder.FindAsync(ChannelId);

		Assert.AreEqual(IImageFinder.NotFoundCode, result.Error!.Code);
	}

	[TestMethod]
	public async Task FindAsync_MessagesCannotBeLoaded_ReturnsLoadError()
	{
		_repository.GetLatestMessagesAsync(default, default)
			.ReturnsForAnyArgs(Result<IReadOnlyList<RestMessage>>.Failure(new Error("Discord.Rejected", "Missing Access")));

		var result = await _finder.FindAsync(ChannelId);

		Assert.AreEqual("Discord.Rejected", result.Error!.Code);
	}

	private static TestMessageBuilder Message() => new TestMessageBuilder().InChannel(ChannelId);

	/// <summary>
	/// Lets the repository return the built messages, newest first.
	/// </summary>
	private void ReturnsMessages(params TestMessageBuilder[] messages)
	{
		IReadOnlyList<RestMessage> built = [..messages.Select(message => message.Build())];
		_repository.GetLatestMessagesAsync(default, default)
			.ReturnsForAnyArgs(Result<IReadOnlyList<RestMessage>>.Success(built));
	}
}
