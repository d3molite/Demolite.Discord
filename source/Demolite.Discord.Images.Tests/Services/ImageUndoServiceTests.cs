using Demolite.Core.Models;
using Demolite.Discord.Images.Interfaces;
using Demolite.Discord.Images.Models;
using Demolite.Discord.Images.Services;
using Demolite.Discord.TestBase;
using NetCord.Rest;
using NSubstitute;

namespace Demolite.Discord.Images.Tests.Services;

[TestClass]
public class ImageUndoServiceTests
{
	private const ulong ChannelId = 55;
	private const ulong ApplicationId = 700;
	private const ulong OtherApplicationId = 701;

	private IChannelMessageRepository _repository = null!;
	private ImageUndoService _service = null!;

	[TestInitialize]
	public void Initialize()
	{
		_repository = Substitute.For<IChannelMessageRepository>();
		_repository.DeleteMessageAsync(default, default).ReturnsForAnyArgs(Result.Success());
		_service = new ImageUndoService(_repository);
	}

	[TestMethod]
	public async Task UndoAsync_AnyChannel_LoadsLastTenMessages()
	{
		ReturnsMessages();

		await _service.UndoAsync(ChannelId, ApplicationId);

		await _repository.Received(1).GetLatestMessagesAsync(ChannelId, 10);
	}

	[TestMethod]
	public async Task UndoAsync_SeveralImageResults_DeletesNewestResult()
	{
		ReturnsMessages(
			Message(1).WithContent("no image"),
			BotImage(2),
			BotImage(3));

		var result = await _service.UndoAsync(ChannelId, ApplicationId);

		Assert.IsTrue(result.IsSuccess);
		await _repository.Received(1).DeleteMessageAsync(ChannelId, 2);
		await _repository.DidNotReceive().DeleteMessageAsync(ChannelId, 3);
	}

	[TestMethod]
	public async Task UndoAsync_MessagesThatAreNoImageResultOfTheBot_SkipsThem()
	{
		ReturnsMessages(
			Message(1).WithAttachment("user.png", 100),
			Message(2).WithAttachment("other.png", 100).AsCommandResponseOf(OtherApplicationId),
			Message(3).AsCommandResponseOf(ApplicationId),
			BotImage(4));

		await _service.UndoAsync(ChannelId, ApplicationId);

		await _repository.Received(1).DeleteMessageAsync(ChannelId, 4);
	}

	[TestMethod]
	public async Task UndoAsync_NoImageResultOfTheBot_ReturnsNoBotImageWithoutDeleting()
	{
		ReturnsMessages(Message(1).WithAttachment("user.png", 100));

		var result = await _service.UndoAsync(ChannelId, ApplicationId);

		Assert.AreEqual(ImageErrors.NoBotImage, result.Error!.Code);
		await _repository.DidNotReceiveWithAnyArgs().DeleteMessageAsync(default, default);
	}

	[TestMethod]
	public async Task UndoAsync_DeleteRejected_ReturnsUndoFailed()
	{
		ReturnsMessages(BotImage(1));
		_repository.DeleteMessageAsync(ChannelId, 1).Returns(Result.Failure(new Error("Discord.Rejected", "rejected")));

		var result = await _service.UndoAsync(ChannelId, ApplicationId);

		Assert.AreEqual(ImageErrors.UndoFailed, result.Error!.Code);
	}

	[TestMethod]
	public async Task UndoAsync_MessagesCannotBeLoaded_ReturnsUndoFailed()
	{
		_repository.GetLatestMessagesAsync(default, default)
			.ReturnsForAnyArgs(Result<IReadOnlyList<RestMessage>>.Failure(new Error("Discord.Rejected", "rejected")));

		var result = await _service.UndoAsync(ChannelId, ApplicationId);

		Assert.AreEqual(ImageErrors.UndoFailed, result.Error!.Code);
	}

	private static TestMessageBuilder Message(ulong messageId) => new TestMessageBuilder().InChannel(ChannelId).WithId(messageId);

	private static TestMessageBuilder BotImage(ulong messageId)
		=> Message(messageId).WithAttachment("image.gif", 100).AsCommandResponseOf(ApplicationId);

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
