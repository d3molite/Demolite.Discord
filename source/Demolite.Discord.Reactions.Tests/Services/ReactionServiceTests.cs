using Demolite.Core.Models;
using Demolite.Discord.Core.Configuration;
using Demolite.Discord.Reactions.Interfaces;
using Demolite.Discord.Reactions.Services;
using NSubstitute;

namespace Demolite.Discord.Reactions.Tests.Services;

[TestClass]
public class ReactionServiceTests
{
	private const ulong GuildId = 1;
	private const ulong ChannelId = 55;
	private const ulong MessageId = 99;

	private IReactionRepository _repository = null!;

	[TestInitialize]
	public void Initialize()
	{
		_repository = Substitute.For<IReactionRepository>();
		_repository.AddEmojiAsync(default, default, null!).ReturnsForAnyArgs(Result.Success());
		_repository.ReplyAsync(default, default, null!).ReturnsForAnyArgs(Result.Success());
	}

	[TestMethod]
	public async Task ReactAsync_TriggerAnywhereInAnyCase_AddsEmoji()
	{
		var service = Service(new QueuedRandom(0), Emoji("mirn", ":yeet:", 100));

		await service.ReactAsync(GuildId, ChannelId, MessageId, "Guten MIRNing");

		await _repository.Received(1).AddEmojiAsync(ChannelId, MessageId, ":yeet:");
	}

	[TestMethod]
	public async Task ReactAsync_ReplyEntry_RepliesToMessage()
	{
		var service = Service(new QueuedRandom(0), Reply("focus", "Kaggern", 100));

		await service.ReactAsync(GuildId, ChannelId, MessageId, "focus now");

		await _repository.Received(1).ReplyAsync(ChannelId, MessageId, "Kaggern");
	}

	[TestMethod]
	public async Task ReactAsync_NoTriggerInText_DoesNothing()
	{
		var random = new QueuedRandom();
		var service = Service(random, Emoji("mirn", ":yeet:", 100));

		await service.ReactAsync(GuildId, ChannelId, MessageId, "hello");

		AssertNothingSent();
		Assert.AreEqual(0, random.RequestedMaxValues.Count);
	}

	[TestMethod]
	public async Task ReactAsync_UnknownGuild_DoesNothing()
	{
		var service = Service(new QueuedRandom(0), Emoji("mirn", ":yeet:", 100));

		await service.ReactAsync(2, ChannelId, MessageId, "mirn");

		AssertNothingSent();
	}

	[TestMethod]
	public async Task ReactAsync_AnyMessage_RollsOnceBetween0And99()
	{
		var random = new QueuedRandom(0);
		var service = Service(random, Emoji("mirn", ":a:", 100), Emoji("mirn", ":b:", 50));

		await service.ReactAsync(GuildId, ChannelId, MessageId, "mirn");

		Assert.AreEqual(100, random.RequestedMaxValues[0]);
	}

	[TestMethod]
	[DataRow(29, true)]
	[DataRow(30, false)]
	public async Task ReactAsync_Chance30_PassesForRollsBelow30(int roll, bool passes)
	{
		var service = Service(new QueuedRandom(roll), Emoji("mirn", ":yeet:", 30));

		await service.ReactAsync(GuildId, ChannelId, MessageId, "mirn");

		await _repository.Received(passes ? 1 : 0).AddEmojiAsync(ChannelId, MessageId, ":yeet:");
	}

	[TestMethod]
	public async Task ReactAsync_ChanceZero_NeverPasses()
	{
		var service = Service(new QueuedRandom(0), Emoji("mirn", ":yeet:", 0));

		await service.ReactAsync(GuildId, ChannelId, MessageId, "mirn");

		AssertNothingSent();
	}

	[TestMethod]
	public async Task ReactAsync_ChanceHundred_AlwaysPasses()
	{
		var service = Service(new QueuedRandom(99), Emoji("mirn", ":yeet:", 100));

		await service.ReactAsync(GuildId, ChannelId, MessageId, "mirn");

		await _repository.Received(1).AddEmojiAsync(ChannelId, MessageId, ":yeet:");
	}

	[TestMethod]
	public async Task ReactAsync_SeveralEntriesPass_UsesLowestChance()
	{
		var service = Service(new QueuedRandom(10), Emoji("fokus", ":smirk:", 60), Reply("fokus", "Kaggern", 50));

		await service.ReactAsync(GuildId, ChannelId, MessageId, "fokus");

		await _repository.Received(1).ReplyAsync(ChannelId, MessageId, "Kaggern");
		await _repository.DidNotReceiveWithAnyArgs().AddEmojiAsync(default, default, null!);
	}

	[TestMethod]
	public async Task ReactAsync_LowestChanceFailsRoll_UsesNextPassingEntry()
	{
		var service = Service(new QueuedRandom(55), Emoji("fokus", ":smirk:", 60), Reply("fokus", "Kaggern", 50));

		await service.ReactAsync(GuildId, ChannelId, MessageId, "fokus");

		await _repository.Received(1).AddEmojiAsync(ChannelId, MessageId, ":smirk:");
	}

	[TestMethod]
	[DataRow(0, "first")]
	[DataRow(1, "second")]
	public async Task ReactAsync_SameLowestChance_PicksOneAtRandom(int pick, string expected)
	{
		var random = new QueuedRandom(0, pick);
		var service = Service(random, Reply("air", "first", 69), Reply("air", "second", 69));

		await service.ReactAsync(GuildId, ChannelId, MessageId, "airfryer");

		Assert.AreEqual(2, random.RequestedMaxValues[1]);
		await _repository.Received(1).ReplyAsync(ChannelId, MessageId, expected);
	}

	[TestMethod]
	[DataRow(0, true)]
	[DataRow(1, false)]
	public async Task ReactAsync_EntryWithReplyAndEmoji_PicksOneAtRandom(int pick, bool replies)
	{
		var entry = new ReactionEntry { Trigger = "mirn", Reply = "Mirn!", Emoji = ":yeet:", Chance = 100 };
		var service = Service(new QueuedRandom(0, pick), entry);

		await service.ReactAsync(GuildId, ChannelId, MessageId, "mirn");

		await _repository.Received(replies ? 1 : 0).ReplyAsync(ChannelId, MessageId, "Mirn!");
		await _repository.Received(replies ? 0 : 1).AddEmojiAsync(ChannelId, MessageId, ":yeet:");
	}

	[TestMethod]
	public async Task ReactAsync_EntryWithoutReplyAndEmoji_IsIgnored()
	{
		var service = Service(
			new QueuedRandom(10),
			new ReactionEntry { Trigger = "mirn", Chance = 20 },
			Emoji("mirn", ":yeet:", 50));

		await service.ReactAsync(GuildId, ChannelId, MessageId, "mirn");

		await _repository.Received(1).AddEmojiAsync(ChannelId, MessageId, ":yeet:");
	}

	[TestMethod]
	public async Task ReactAsync_SeveralTriggersMatch_ReactsOnlyOnce()
	{
		var service = Service(new QueuedRandom(0), Emoji("mirn", ":a:", 100), Reply("morgen", "Moin", 100));

		await service.ReactAsync(GuildId, ChannelId, MessageId, "mirn morgen");

		Assert.AreEqual(1, _repository.ReceivedCalls().Count());
	}

	[TestMethod]
	public async Task ReactAsync_ReactionFails_DoesNotThrow()
	{
		_repository.AddEmojiAsync(default, default, null!).ReturnsForAnyArgs(Result.Failure(new Error("Discord.Rejected", "Unknown Emoji")));
		var service = Service(new QueuedRandom(0), Emoji("mirn", ":yeet:", 100));

		await service.ReactAsync(GuildId, ChannelId, MessageId, "mirn");
	}

	private ReactionService Service(Random random, params ReactionEntry[] entries)
	{
		var guildConfigs = new Dictionary<ulong, GuildConfig>
		{
			[GuildId] = new() { Id = GuildId, Name = "Guild", Reactions = [..entries] }
		};

		return new ReactionService(guildConfigs, _repository, random);
	}

	private static ReactionEntry Emoji(string trigger, string emoji, int chance)
		=> new() { Trigger = trigger, Emoji = emoji, Chance = chance };

	private static ReactionEntry Reply(string trigger, string reply, int chance)
		=> new() { Trigger = trigger, Reply = reply, Chance = chance };

	private void AssertNothingSent() => Assert.AreEqual(0, _repository.ReceivedCalls().Count());
}
