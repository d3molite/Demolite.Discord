using Demolite.Discord.Core.Configuration;
using Demolite.Discord.Logging.Cache;
using Demolite.Discord.Logging.Interfaces;
using Demolite.Discord.Logging.Services;
using Demolite.Discord.TestBase;
using NetCord;
using NetCord.Rest;
using NSubstitute;

namespace Demolite.Discord.Logging.Tests.Services;

[TestClass]
public class LoggingServiceTests
{
	private const ulong LoggedGuildId = 1;
	private const ulong UnloggedGuildId = 2;
	private const ulong UnknownGuildId = 3;
	private const ulong CriticalOnlyGuildId = 4;
	private const ulong DefaultChannelId = 10;
	private const ulong CriticalChannelId = 20;
	private const ulong MessageChannelId = 55;
	private const ulong MessageId = 99;

	private ILogChannelRepository _repository = null!;
	private ILogMessageBuilder _messageBuilder = null!;
	private GuildConfig _loggedGuild = null!;
	private LoggingService _service = null!;

	[TestInitialize]
	public void Initialize()
	{
		_repository = Substitute.For<ILogChannelRepository>();
		_messageBuilder = Substitute.For<ILogMessageBuilder>();
		_messageBuilder.Build(Arg.Any<EmbedProperties>(), Arg.Any<string?>()).Returns([new MessageProperties()]);

		_loggedGuild = new GuildConfig
		{
			Id = LoggedGuildId,
			Name = "Logged",
			LogDefault = DefaultChannelId,
			LogCritical = CriticalChannelId
		};

		var guildConfigs = new Dictionary<ulong, GuildConfig>
		{
			[LoggedGuildId] = _loggedGuild,
			[UnloggedGuildId] = new() { Id = UnloggedGuildId, Name = "Unlogged" },
			[CriticalOnlyGuildId] = new() { Id = CriticalOnlyGuildId, Name = "Critical only", LogCritical = CriticalChannelId }
		};

		_service = new LoggingService(guildConfigs, new ChannelMessageCache(), _messageBuilder, _repository);
	}

	[TestMethod]
	public async Task LogDefault_GuildWithLogChannels_SendsToDefaultChannel()
	{
		await _service.LogDefault(LoggedGuildId, [new EmbedProperties()]);

		await _repository.Received(1).SendMessageAsync(DefaultChannelId, Arg.Any<MessageProperties>());
	}

	[TestMethod]
	public async Task LogCritical_GuildWithLogChannels_SendsToCriticalChannel()
	{
		await _service.LogCritical(LoggedGuildId, [new EmbedProperties()]);

		await _repository.Received(1).SendMessageAsync(CriticalChannelId, Arg.Any<MessageProperties>());
	}

	[TestMethod]
	public async Task LogDefault_GuildWithoutLogChannels_SendsNothing()
	{
		await _service.LogDefault(UnloggedGuildId, [new EmbedProperties()]);

		await _repository.DidNotReceiveWithAnyArgs().SendMessageAsync(default, null!);
	}

	[TestMethod]
	public async Task LogCritical_GuildWithoutLogChannels_SendsNothing()
	{
		await _service.LogCritical(UnloggedGuildId, [new EmbedProperties()]);

		await _repository.DidNotReceiveWithAnyArgs().SendMessageAsync(default, null!);
	}

	[TestMethod]
	public async Task LogDefault_GuildWithOnlyCriticalChannel_SendsNothing()
	{
		await _service.LogDefault(CriticalOnlyGuildId, [new EmbedProperties()]);

		await _repository.DidNotReceiveWithAnyArgs().SendMessageAsync(default, null!);
	}

	[TestMethod]
	public async Task LogCritical_UnknownGuild_SendsNothing()
	{
		await _service.LogCritical(UnknownGuildId, [new EmbedProperties()]);

		await _repository.DidNotReceiveWithAnyArgs().SendMessageAsync(default, null!);
	}

	[TestMethod]
	public async Task LogMessageDeleted_MessageNotInCache_LogsContentUnknownWithChannel()
	{
		await _service.LogMessageDeleted(LoggedGuildId, MessageChannelId, MessageId);

		CollectionAssert.AreEqual(
			new[] { $"A message was deleted in <#{MessageChannelId}> but the content could not be retrieved from cache." },
			LoggedFieldValues());
	}

	[TestMethod]
	public async Task LogMessageDeleted_MessageNotInCacheAndGermanCulture_LogsGermanContentUnknown()
	{
		_loggedGuild.LoggingCulture = "de";

		await _service.LogMessageDeleted(LoggedGuildId, MessageChannelId, MessageId);

		CollectionAssert.AreEqual(
			new[] { $"Eine Nachricht wurde in <#{MessageChannelId}> gelöscht, aber der Inhalt konnte nicht aus dem Cache geladen werden." },
			LoggedFieldValues());
	}

	[TestMethod]
	public async Task LogMessageUpdated_MessageNotInCache_LogsAuthorUnknownOriginalNewTextAndLink()
	{
		var edited = Message().ByAuthor(500, "Alice").WithContent("new text").Build();

		await _service.LogMessageUpdated(edited);

		CollectionAssert.AreEqual(
			new[]
			{
				"A message by user Alice (<@500>) has been edited.",
				"The content could not be retrieved from cache.",
				"new text",
				$"[Link to message](https://discord.com/channels/{LoggedGuildId}/{MessageChannelId}/{MessageId})"
			},
			LoggedFieldValues());
	}

	[TestMethod]
	public async Task LogMessageUpdated_MessageNotInCache_CachesMessageForNextEdit()
	{
		var firstEdit = Message().WithContent("first text").Build();
		var secondEdit = Message().WithContent("second text").Build();

		await _service.LogMessageUpdated(firstEdit);
		await _service.LogMessageUpdated(secondEdit);

		Assert.AreEqual("first text", LoggedFieldValues()[1]);
	}

	[TestMethod]
	public async Task LogTimeoutFailed_AnyFailure_LogsUserAndReasonInRed()
	{
		var user = Message().ByAuthor(500, "Alice").Build().Author;

		await _service.LogTimeoutFailed(LoggedGuildId, user, "Missing Permissions");

		CollectionAssert.AreEqual(
			new[] { "User Alice (<@500>) could not be timed out. Reason: Missing Permissions" },
			LoggedFieldValues());
		Assert.AreEqual(new Color(0xFF0000), LoggedEmbed().Color);
	}

	[TestMethod]
	public async Task LogSpamDeletionFailed_AnyFailure_LogsUserChannelAndReasonInRed()
	{
		var user = Message().ByAuthor(500, "Alice").Build().Author;

		await _service.LogSpamDeletionFailed(LoggedGuildId, user, MessageChannelId, "Unknown Channel");

		CollectionAssert.AreEqual(
			new[] { $"Spam messages by user Alice (<@500>) in <#{MessageChannelId}> could not be deleted. Reason: Unknown Channel" },
			LoggedFieldValues());
		Assert.AreEqual(new Color(0xFF0000), LoggedEmbed().Color);
	}

	[TestMethod]
	public async Task LogUserBannedBySync_AnyOrigin_LogsBanAndOrigin()
	{
		var user = Message().ByAuthor(500, "Alice").Build().Author;

		await _service.LogUserBannedBySync(LoggedGuildId, user, "Alpha");

		CollectionAssert.AreEqual(
			new[] { "User Alice (<@500>) has been banned from the server.", "Ban synced from Guild: Alpha" },
			LoggedFieldValues());
	}

	[TestMethod]
	public async Task LogUserUnbannedBySync_AnyOrigin_LogsUnbanAndOrigin()
	{
		var user = Message().ByAuthor(500, "Alice").Build().Author;

		await _service.LogUserUnbannedBySync(LoggedGuildId, user, "Alpha");

		CollectionAssert.AreEqual(
			new[] { "User Alice (<@500>) has been unbanned.", "Unban synced from Guild: Alpha" },
			LoggedFieldValues());
	}

	[TestMethod]
	public async Task LogBanSyncFailed_AnyFailure_LogsUserOriginAndReasonInRed()
	{
		var user = Message().ByAuthor(500, "Alice").Build().Author;

		await _service.LogBanSyncFailed(LoggedGuildId, user, "Alpha", "Missing Permissions");

		CollectionAssert.AreEqual(
			new[] { "The ban of user Alice (<@500>) from Alpha could not be synced. Reason: Missing Permissions" },
			LoggedFieldValues());
		Assert.AreEqual(new Color(0xFF0000), LoggedEmbed().Color);
	}

	[TestMethod]
	public async Task LogNicknameFailed_AnyFailure_LogsNicknameAndReasonInRed()
	{
		await _service.LogNicknameFailed(LoggedGuildId, "Guard", "Missing Permissions");

		CollectionAssert.AreEqual(
			new[] { "The nickname \"Guard\" could not be set. Reason: Missing Permissions" },
			LoggedFieldValues());
		Assert.AreEqual(new Color(0xFF0000), LoggedEmbed().Color);
	}

	[TestMethod]
	public async Task LogNicknameResetFailed_AnyFailure_LogsResetAndReasonInRed()
	{
		await _service.LogNicknameResetFailed(LoggedGuildId, "Missing Permissions");

		CollectionAssert.AreEqual(
			new[] { "The nickname could not be reset. Reason: Missing Permissions" },
			LoggedFieldValues());
		Assert.AreEqual(new Color(0xFF0000), LoggedEmbed().Color);
	}

	[TestMethod]
	public async Task LogFeedbackFailed_AnyFailure_LogsUserAndReasonInRed()
	{
		var user = Message().ByAuthor(500, "Alice").Build().Author;

		await _service.LogFeedbackFailed(LoggedGuildId, user, "Missing Access");

		CollectionAssert.AreEqual(
			new[] { "Feedback from user Alice (<@500>) could not be posted. Reason: Missing Access" },
			LoggedFieldValues());
		Assert.AreEqual(new Color(0xFF0000), LoggedEmbed().Color);
	}

	[TestMethod]
	public async Task LogFeedbackFailed_AnyFailure_SendsToCriticalChannel()
	{
		var user = Message().ByAuthor(500, "Alice").Build().Author;

		await _service.LogFeedbackFailed(LoggedGuildId, user, "Missing Access");

		await _repository.Received(1).SendMessageAsync(CriticalChannelId, Arg.Any<MessageProperties>());
	}

	private static TestMessageBuilder Message()
		=> new TestMessageBuilder().InGuild(LoggedGuildId).InChannel(MessageChannelId).WithId(MessageId);

	/// <summary>
	/// Returns the last embed handed to the message builder.
	/// </summary>
	private EmbedProperties LoggedEmbed()
		=> (EmbedProperties)_messageBuilder.ReceivedCalls().Last().GetArguments()[0]!;

	/// <summary>
	/// Returns the field values of the last embed handed to the message builder.
	/// </summary>
	private List<string?> LoggedFieldValues() => LoggedEmbed().Fields!.Select(field => field.Value).ToList();
}
