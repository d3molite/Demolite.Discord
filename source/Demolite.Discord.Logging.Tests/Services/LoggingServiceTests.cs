using Demolite.Discord.Core.Configuration;
using Demolite.Discord.Logging.Cache;
using Demolite.Discord.Logging.Interfaces;
using Demolite.Discord.Logging.Services;
using Demolite.Discord.TestBase;
using NetCord.Rest;
using NSubstitute;

namespace Demolite.Discord.Logging.Tests.Services;

[TestClass]
public class LoggingServiceTests
{
	private const ulong GuardedGuildId = 1;
	private const ulong UnguardedGuildId = 2;
	private const ulong UnknownGuildId = 3;
	private const ulong DefaultChannelId = 10;
	private const ulong CriticalChannelId = 20;
	private const ulong MessageChannelId = 55;
	private const ulong MessageId = 99;

	private ILogChannelRepository _repository = null!;
	private ILogMessageBuilder _messageBuilder = null!;
	private GuildConfig _guardedGuild = null!;
	private LoggingService _service = null!;

	[TestInitialize]
	public void Initialize()
	{
		_repository = Substitute.For<ILogChannelRepository>();
		_messageBuilder = Substitute.For<ILogMessageBuilder>();
		_messageBuilder.Build(Arg.Any<EmbedProperties>(), Arg.Any<string?>()).Returns([new MessageProperties()]);

		_guardedGuild = new GuildConfig
		{
			Id = GuardedGuildId,
			Name = "Guarded",
			GuardConfig = new GuardConfig { LogDefault = DefaultChannelId, LogCritical = CriticalChannelId }
		};

		var guildConfigs = new Dictionary<ulong, GuildConfig>
		{
			[GuardedGuildId] = _guardedGuild,
			[UnguardedGuildId] = new() { Id = UnguardedGuildId, Name = "Unguarded" }
		};

		_service = new LoggingService(guildConfigs, new ChannelMessageCache(), _messageBuilder, _repository);
	}

	[TestMethod]
	public async Task LogDefault_GuildWithGuardConfig_SendsToDefaultChannel()
	{
		await _service.LogDefault(GuardedGuildId, [new EmbedProperties()]);

		await _repository.Received(1).SendMessageAsync(DefaultChannelId, Arg.Any<MessageProperties>());
	}

	[TestMethod]
	public async Task LogCritical_GuildWithGuardConfig_SendsToCriticalChannel()
	{
		await _service.LogCritical(GuardedGuildId, [new EmbedProperties()]);

		await _repository.Received(1).SendMessageAsync(CriticalChannelId, Arg.Any<MessageProperties>());
	}

	[TestMethod]
	public async Task LogDefault_GuildWithoutGuardConfig_SendsNothing()
	{
		await _service.LogDefault(UnguardedGuildId, [new EmbedProperties()]);

		await _repository.DidNotReceiveWithAnyArgs().SendMessageAsync(default, null!);
	}

	[TestMethod]
	public async Task LogCritical_GuildWithoutGuardConfig_SendsNothing()
	{
		await _service.LogCritical(UnguardedGuildId, [new EmbedProperties()]);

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
		await _service.LogMessageDeleted(GuardedGuildId, MessageChannelId, MessageId);

		CollectionAssert.AreEqual(
			new[] { $"A message was deleted in <#{MessageChannelId}> but the content could not be retrieved from cache." },
			LoggedFieldValues());
	}

	[TestMethod]
	public async Task LogMessageDeleted_MessageNotInCacheAndGermanCulture_LogsGermanContentUnknown()
	{
		_guardedGuild.LoggingCulture = "de";

		await _service.LogMessageDeleted(GuardedGuildId, MessageChannelId, MessageId);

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
				$"[Link to message](https://discord.com/channels/{GuardedGuildId}/{MessageChannelId}/{MessageId})"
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

	private static TestMessageBuilder Message()
		=> new TestMessageBuilder().InGuild(GuardedGuildId).InChannel(MessageChannelId).WithId(MessageId);

	/// <summary>
	/// Returns the field values of the last embed handed to the message builder.
	/// </summary>
	private List<string?> LoggedFieldValues()
	{
		var embed = (EmbedProperties)_messageBuilder.ReceivedCalls().Last().GetArguments()[0]!;
		return embed.Fields!.Select(field => field.Value).ToList();
	}
}
