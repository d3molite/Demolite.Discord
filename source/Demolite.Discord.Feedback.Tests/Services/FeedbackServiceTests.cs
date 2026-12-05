using Demolite.Core.Models;
using Demolite.Discord.Core.Configuration;
using Demolite.Discord.Feedback.Interfaces;
using Demolite.Discord.Feedback.Services;
using Demolite.Discord.Logging.Interfaces;
using Demolite.Discord.TestBase;
using Microsoft.Extensions.Time.Testing;
using NetCord;
using NetCord.Rest;
using NSubstitute;

namespace Demolite.Discord.Feedback.Tests.Services;

[TestClass]
public class FeedbackServiceTests
{
	private const ulong GuildId = 1;
	private const ulong GuildWithoutFeedbackId = 2;
	private const ulong FeedbackChannelId = 70;

	private FakeTimeProvider _timeProvider = null!;
	private IFeedbackRepository _repository = null!;
	private ILoggingService _loggingService = null!;
	private FeedbackService _service = null!;
	private User _user = null!;

	[TestInitialize]
	public void Initialize()
	{
		_timeProvider = new FakeTimeProvider(new DateTimeOffset(2026, 12, 4, 23, 30, 0, TimeSpan.Zero));
		_repository = Substitute.For<IFeedbackRepository>();
		_loggingService = Substitute.For<ILoggingService>();
		_repository.PostAsync(default, null!).ReturnsForAnyArgs(Result.Success());
		_user = new TestMessageBuilder().ByAuthor(500, "Alice").Build().Author;

		var guildConfigs = new Dictionary<ulong, GuildConfig>
		{
			[GuildId] = new()
			{
				Id = GuildId,
				Name = "Guild",
				ToolsConfig = new ToolsConfig { FeedbackChannelId = FeedbackChannelId }
			},
			[GuildWithoutFeedbackId] = new() { Id = GuildWithoutFeedbackId, Name = "No feedback" }
		};

		_service = new FeedbackService(guildConfigs, _repository, _loggingService, _timeProvider);
	}

	[TestMethod]
	public void IsAvailable_GuildWithFeedbackChannel_ReturnsTrue()
	{
		Assert.IsTrue(_service.IsAvailable(GuildId));
	}

	[TestMethod]
	public void IsAvailable_GuildWithoutFeedbackChannel_ReturnsFalse()
	{
		Assert.IsFalse(_service.IsAvailable(GuildWithoutFeedbackId));
	}

	[TestMethod]
	public async Task SendAsync_GuildWithoutFeedbackChannel_ReturnsNotAvailableAndPostsNothing()
	{
		var outcome = await _service.SendAsync(GuildWithoutFeedbackId, _user, "Hello");

		Assert.AreEqual(FeedbackOutcome.NotAvailable, outcome);
		await _repository.DidNotReceiveWithAnyArgs().PostAsync(default, null!);
	}

	[TestMethod]
	public async Task SendAsync_PostSucceeds_PostsToFeedbackChannelAndReturnsSent()
	{
		var outcome = await _service.SendAsync(GuildId, _user, "Hello");

		Assert.AreEqual(FeedbackOutcome.Sent, outcome);
		await _repository.Received(1).PostAsync(FeedbackChannelId, Arg.Any<MessageProperties>());
	}

	[TestMethod]
	public async Task SendAsync_AnyText_HeaderNamesUserAndUtcDate()
	{
		await _service.SendAsync(GuildId, _user, "Hello");

		Assert.AreEqual("Feedback from <@500> on 04.12.2026", PostedMessage().Content);
	}

	[TestMethod]
	public async Task SendAsync_LongText_SplitsIntoNumberedPartsAtWordBorders()
	{
		var text = string.Join(' ', Enumerable.Repeat("word", 300));

		await _service.SendAsync(GuildId, _user, text);

		var embeds = PostedMessage().Embeds!.ToList();
		CollectionAssert.AreEqual(new[] { "1/2", "2/2" }, embeds.Select(embed => embed.Title).ToList());
		Assert.IsTrue(embeds.All(embed => embed.Description!.Length <= 1000));
		Assert.IsTrue(embeds.All(embed => embed.Description!.Split(' ').All(word => word == "word")));
	}

	[TestMethod]
	public async Task SendAsync_AnyText_MentionsNobody()
	{
		await _service.SendAsync(GuildId, _user, "@everyone hello");

		var mentions = PostedMessage().AllowedMentions!;
		Assert.IsFalse(mentions.Everyone);
		Assert.IsFalse(mentions.ReplyMention);
		Assert.AreEqual(0, mentions.AllowedUsers?.Count() ?? 0);
		Assert.AreEqual(0, mentions.AllowedRoles?.Count() ?? 0);
	}

	[TestMethod]
	public async Task SendAsync_PostFails_ReturnsFailedAndLogsUserAndReason()
	{
		_repository.PostAsync(default, null!)
			.ReturnsForAnyArgs(Result.Failure(new Error("Discord.Rejected", "Missing Access")));

		var outcome = await _service.SendAsync(GuildId, _user, "Hello");

		Assert.AreEqual(FeedbackOutcome.Failed, outcome);
		await _loggingService.Received(1).LogFeedbackFailed(GuildId, _user, "Missing Access");
	}

	[TestMethod]
	public async Task SendAsync_PostSucceeds_LogsNothing()
	{
		await _service.SendAsync(GuildId, _user, "Hello");

		await _loggingService.DidNotReceiveWithAnyArgs().LogFeedbackFailed(default, null!, null!);
	}

	/// <summary>
	/// Returns the message handed to the repository.
	/// </summary>
	private MessageProperties PostedMessage()
		=> (MessageProperties)_repository.ReceivedCalls().Single().GetArguments()[1]!;
}
