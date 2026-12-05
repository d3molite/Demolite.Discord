using Demolite.Core.Models;
using Demolite.Discord.Voice.Cache;
using Demolite.Discord.Voice.Interfaces;
using Demolite.Discord.Voice.Services;
using Microsoft.Extensions.Time.Testing;
using NSubstitute;

namespace Demolite.Discord.Voice.Tests.Services;

[TestClass]
public class VoiceRenameServiceTests
{
	private const ulong GuildId = 1;
	private const ulong ChannelId = 40;
	private const ulong UserId = 500;
	private const int ChannelNumber = 3;

	private FakeTimeProvider _timeProvider = null!;
	private IVoiceChannelRenameAccessChecker _access = null!;
	private IVoiceChannelRepository _repository = null!;
	private VoiceRenameService _service = null!;

	[TestInitialize]
	public void Initialize()
	{
		_timeProvider = new FakeTimeProvider();
		_access = Substitute.For<IVoiceChannelRenameAccessChecker>();
		_repository = Substitute.For<IVoiceChannelRepository>();

		_access.CanRename(GuildId, ChannelId, UserId).Returns(true);
		_repository.RenameAsync(default, null!).ReturnsForAnyArgs(Result.Success());

		var channels = new VoiceChannelCache();
		channels.Add(ChannelId, GuildId, ChannelNumber);

		_service = new VoiceRenameService(_access, channels, _repository, _timeProvider);
	}

	[TestMethod]
	public async Task RenameAsync_ValidName_RenamesWithChannelNumber()
	{
		var outcome = await _service.RenameAsync(GuildId, ChannelId, UserId, " Gaming ");

		Assert.AreEqual(VoiceRenameOutcome.Renamed, outcome);
		await _repository.Received(1).RenameAsync(ChannelId, "3 | Gaming");
	}

	[TestMethod]
	public async Task RenameAsync_UserNotAllowed_ReturnsNotAllowedWithoutRenaming()
	{
		_access.CanRename(GuildId, ChannelId, UserId).Returns(false);

		var outcome = await _service.RenameAsync(GuildId, ChannelId, UserId, "Gaming");

		Assert.AreEqual(VoiceRenameOutcome.NotAllowed, outcome);
		await _repository.DidNotReceiveWithAnyArgs().RenameAsync(default, null!);
	}

	[TestMethod]
	public async Task RenameAsync_OnlySpaces_ReturnsEmptyNameWithoutRenaming()
	{
		var outcome = await _service.RenameAsync(GuildId, ChannelId, UserId, "   ");

		Assert.AreEqual(VoiceRenameOutcome.EmptyName, outcome);
		await _repository.DidNotReceiveWithAnyArgs().RenameAsync(default, null!);
	}

	[TestMethod]
	public async Task RenameAsync_ThirdRenameWithinTenMinutes_ReturnsLimitReachedWithoutRenaming()
	{
		await _service.RenameAsync(GuildId, ChannelId, UserId, "First");
		await _service.RenameAsync(GuildId, ChannelId, UserId, "Second");
		_timeProvider.Advance(TimeSpan.FromMinutes(9));

		var outcome = await _service.RenameAsync(GuildId, ChannelId, UserId, "Third");

		Assert.AreEqual(VoiceRenameOutcome.LimitReached, outcome);
		await _repository.DidNotReceive().RenameAsync(ChannelId, "3 | Third");
	}

	[TestMethod]
	public async Task RenameAsync_ThirdRenameAfterTenMinutes_Renames()
	{
		await _service.RenameAsync(GuildId, ChannelId, UserId, "First");
		await _service.RenameAsync(GuildId, ChannelId, UserId, "Second");
		_timeProvider.Advance(TimeSpan.FromMinutes(10));

		var outcome = await _service.RenameAsync(GuildId, ChannelId, UserId, "Third");

		Assert.AreEqual(VoiceRenameOutcome.Renamed, outcome);
	}

	[TestMethod]
	public async Task RenameAsync_DiscordRejects_ReturnsFailed()
	{
		_repository.RenameAsync(default, null!).ReturnsForAnyArgs(Result.Failure(new Error("Discord.Rejected", "Rate limited")));

		var outcome = await _service.RenameAsync(GuildId, ChannelId, UserId, "Gaming");

		Assert.AreEqual(VoiceRenameOutcome.Failed, outcome);
	}

	[TestMethod]
	public async Task RenameAsync_FailedRenames_DoNotCountTowardLimit()
	{
		_repository.RenameAsync(default, null!).ReturnsForAnyArgs(Result.Failure(new Error("Discord.Rejected", "Rate limited")));
		await _service.RenameAsync(GuildId, ChannelId, UserId, "First");
		await _service.RenameAsync(GuildId, ChannelId, UserId, "Second");
		_repository.RenameAsync(default, null!).ReturnsForAnyArgs(Result.Success());

		var outcome = await _service.RenameAsync(GuildId, ChannelId, UserId, "Third");

		Assert.AreEqual(VoiceRenameOutcome.Renamed, outcome);
	}
}
