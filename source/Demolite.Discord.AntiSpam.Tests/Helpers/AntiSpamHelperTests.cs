using Demolite.Discord.AntiSpam.Helpers;
using Demolite.Discord.AntiSpam.Interfaces;
using Demolite.Discord.Core.Configuration;
using Demolite.Discord.TestBase;
using Microsoft.Extensions.Time.Testing;
using NetCord;
using NetCord.Gateway;
using NSubstitute;

namespace Demolite.Discord.AntiSpam.Tests.Helpers;

[TestClass]
public class AntiSpamHelperTests
{
	private const ulong GuildId = 1;
	private const ulong AuthorId = 500;
	private const ulong ChatChannelId = 55;
	private const ulong HoneypotChannelId = 77;

	private static readonly TimeSpan PunishmentDelay = TimeSpan.FromSeconds(2);

	private FakeTimeProvider _timeProvider = null!;
	private ISpamPunisher _punisher = null!;
	private AntiSpamHelper _helper = null!;
	private readonly List<Task> _punishments = [];
	private ulong _nextMessageId = 1;

	[TestInitialize]
	public void Initialize()
	{
		_timeProvider = new FakeTimeProvider();
		_punisher = Substitute.For<ISpamPunisher>();

		GuildConfig[] guildConfigs =
		[
			new()
			{
				Id = GuildId,
				Name = "Guild",
				GuardConfig = new GuardConfig
				{
					LogDefault = 10,
					LogCritical = 20,
					HoneyPotChannelId = HoneypotChannelId,
					AntispamExceptions = ["!ok"]
				}
			}
		];

		_helper = new AntiSpamHelper(guildConfigs, _punisher, _timeProvider);
	}

	[TestMethod]
	public async Task CheckForSpam_SixIdenticalTexts_TimesOutAuthor()
	{
		PostTimes(6, "spam");

		await FinishPunishmentsAsync();

		await _punisher.Received(1).TimeOutAsync(GuildId, Arg.Is<User>(user => user.Id == AuthorId));
	}

	[TestMethod]
	public async Task CheckForSpam_FiveIdenticalTexts_PunishesNothing()
	{
		PostTimes(5, "spam");

		await FinishPunishmentsAsync();

		await _punisher.DidNotReceiveWithAnyArgs().TimeOutAsync(default, null!);
	}

	[TestMethod]
	public async Task CheckForSpam_RepeatedTextBetweenOtherMessages_DeletesOnlyRepeated()
	{
		var repeated = new List<ulong>();
		foreach (var text in new[] { "hello", "spam", "spam", "how are you", "spam", "spam", "nice", "spam", "spam" })
		{
			var id = Post(text);
			if (text == "spam")
				repeated.Add(id);
		}

		await FinishPunishmentsAsync();

		CollectionAssert.AreEquivalent(repeated, DeletedMessageIds());
	}

	[TestMethod]
	public async Task CheckForSpam_MatchingMessageDuringWait_DeletesItButNotOthers()
	{
		var repeated = PostTimes(6, "spam");
		repeated.Add(Post("spam"));
		Post("something else");

		await FinishPunishmentsAsync();

		CollectionAssert.AreEquivalent(repeated, DeletedMessageIds());
	}

	[TestMethod]
	public async Task CheckForSpam_HoneypotMessage_DeletesItAndIdenticalTrackedMessages()
	{
		Post("hello");
		var identical = Post("buy now");
		var honeypot = Post("buy now", HoneypotChannelId);

		await FinishPunishmentsAsync();

		await _punisher.Received(1).TimeOutAsync(GuildId, Arg.Is<User>(user => user.Id == AuthorId));
		CollectionAssert.AreEquivalent(new[] { identical, honeypot }, DeletedMessageIds());
	}

	[TestMethod]
	public async Task CheckForSpam_MessagesWithExceptionPrefix_PunishesNothing()
	{
		PostTimes(6, "!ok roll the dice");

		await FinishPunishmentsAsync();

		await _punisher.DidNotReceiveWithAnyArgs().TimeOutAsync(default, null!);
	}

	private List<ulong> PostTimes(int count, string text)
		=> Enumerable.Range(0, count).Select(_ => Post(text)).ToList();

	private ulong Post(string text, ulong channelId = ChatChannelId)
	{
		var id = _nextMessageId++;
		var message = new TestMessageBuilder()
			.InGuild(GuildId)
			.InChannel(channelId)
			.WithId(id)
			.ByAuthor(AuthorId)
			.WithContent(text)
			.Build();

		_punishments.Add(_helper.CheckForSpam(message));
		return id;
	}

	private async Task FinishPunishmentsAsync()
	{
		_timeProvider.Advance(PunishmentDelay);
		await Task.WhenAll(_punishments);
	}

	private List<ulong> DeletedMessageIds()
		=> _punisher.ReceivedCalls()
			.Where(call => call.GetMethodInfo().Name == nameof(ISpamPunisher.DeleteMessagesAsync))
			.SelectMany(call => (IEnumerable<Message>)call.GetArguments()[2]!)
			.Select(message => message.Id)
			.ToList();
}
