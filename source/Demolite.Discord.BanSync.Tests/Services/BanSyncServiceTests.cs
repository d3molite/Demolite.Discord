using Demolite.Core.Models;
using Demolite.Discord.BanSync.Interfaces;
using Demolite.Discord.BanSync.Services;
using Demolite.Discord.Core.Configuration;
using Demolite.Discord.Logging.Interfaces;
using Demolite.Discord.TestBase;
using Microsoft.Extensions.Time.Testing;
using NetCord;
using NSubstitute;
using NSubstitute.ExceptionExtensions;

namespace Demolite.Discord.BanSync.Tests.Services;

[TestClass]
public class BanSyncServiceTests
{
	private const ulong AlphaId = 1;
	private const ulong BetaId = 2;
	private const ulong GammaId = 3;
	private const ulong UnconfiguredGuildId = 9;

	private static readonly Error Rejection = new("Discord.Rejected", "Missing Permissions");

	private FakeTimeProvider _timeProvider = null!;
	private IBanRepository _repository = null!;
	private ILoggingService _loggingService = null!;
	private BanSyncService _service = null!;
	private User _user = null!;

	[TestInitialize]
	public void Initialize()
	{
		_timeProvider = new FakeTimeProvider();
		_repository = Substitute.For<IBanRepository>();
		_loggingService = Substitute.For<ILoggingService>();
		_user = new TestMessageBuilder().ByAuthor(500).Build().Author;

		_repository.GetGuildNameAsync(default).ReturnsForAnyArgs(Result<string>.Success("Other"));
		_repository.GetGuildNameAsync(AlphaId).Returns(Result<string>.Success("Alpha"));
		_repository.GetBanReasonAsync(default, default).ReturnsForAnyArgs(Result<string>.Success("spamming"));
		_repository.BanAsync(default, default, null!).ReturnsForAnyArgs(Result.Success());
		_repository.UnbanAsync(default, default, null!).ReturnsForAnyArgs(Result.Success());

		var guildConfigs = new Dictionary<ulong, GuildConfig>
		{
			[AlphaId] = new() { Id = AlphaId, Name = "alpha-config" },
			[BetaId] = new() { Id = BetaId, Name = "beta-config" },
			[GammaId] = new() { Id = GammaId, Name = "gamma-config" }
		};

		_service = new BanSyncService(guildConfigs, _repository, _loggingService, _timeProvider);
	}

	[TestMethod]
	public async Task HandleBanAsync_BanInConfiguredGuild_BansInAllOtherGuilds()
	{
		await _service.HandleBanAsync(AlphaId, _user);

		await _repository.Received(1).BanAsync(BetaId, _user.Id, Arg.Any<string>());
		await _repository.Received(1).BanAsync(GammaId, _user.Id, Arg.Any<string>());
		await _repository.DidNotReceive().BanAsync(AlphaId, Arg.Any<ulong>(), Arg.Any<string>());
	}

	[TestMethod]
	public async Task HandleBanAsync_OriginalBanWithReason_AddsReasonAfterOrigin()
	{
		await _service.HandleBanAsync(AlphaId, _user);

		await _repository.Received(1).BanAsync(BetaId, _user.Id, "Ban Sync from Alpha: spamming");
	}

	[TestMethod]
	public async Task HandleBanAsync_OriginalBanWithoutReason_UsesOriginOnly()
	{
		_repository.GetBanReasonAsync(AlphaId, _user.Id).Returns(Result<string>.Success(string.Empty));

		await _service.HandleBanAsync(AlphaId, _user);

		await _repository.Received(1).BanAsync(BetaId, _user.Id, "Ban Sync from Alpha");
	}

	[TestMethod]
	public async Task HandleBanAsync_DiscordNameUnavailable_UsesConfiguredName()
	{
		_repository.GetGuildNameAsync(AlphaId).Returns(Result<string>.Failure(Rejection));

		await _service.HandleBanAsync(AlphaId, _user);

		await _repository.Received(1).BanAsync(BetaId, _user.Id, "Ban Sync from alpha-config: spamming");
	}

	[TestMethod]
	public async Task HandleBanAsync_LongReason_CutsReasonAt512Characters()
	{
		_repository.GetBanReasonAsync(AlphaId, _user.Id).Returns(Result<string>.Success(new string('a', 600)));

		await _service.HandleBanAsync(AlphaId, _user);

		await _repository.Received(1).BanAsync(BetaId, _user.Id, Arg.Is<string>(reason => reason.Length == 512));
	}

	[TestMethod]
	public async Task HandleBanAsync_BanInUnconfiguredGuild_SyncsNothing()
	{
		await _service.HandleBanAsync(UnconfiguredGuildId, _user);

		await _repository.DidNotReceiveWithAnyArgs().BanAsync(default, default, null!);
	}

	[TestMethod]
	public async Task HandleBanAsync_OriginalBan_LogsBanWithoutOrigin()
	{
		await _service.HandleBanAsync(AlphaId, _user);

		await _loggingService.Received(1).LogUserBanned(AlphaId, _user);
	}

	[TestMethod]
	public async Task HandleBanAsync_SyncedBanEvent_LogsBanWithOrigin()
	{
		await _service.HandleBanAsync(AlphaId, _user);

		await _service.HandleBanAsync(BetaId, _user);

		await _loggingService.Received(1).LogUserBannedBySync(BetaId, _user, "Alpha");
	}

	[TestMethod]
	public async Task HandleBanAsync_SyncedBanEvent_DoesNotSyncAgain()
	{
		await _service.HandleBanAsync(AlphaId, _user);

		await _service.HandleBanAsync(BetaId, _user);

		await _repository.Received(2).BanAsync(Arg.Any<ulong>(), _user.Id, Arg.Any<string>());
	}

	[TestMethod]
	public async Task HandleBanAsync_BanEventMoreThanOneMinuteAfterSync_SyncsAsNewBan()
	{
		await _service.HandleBanAsync(AlphaId, _user);
		_timeProvider.Advance(TimeSpan.FromMinutes(2));

		await _service.HandleBanAsync(BetaId, _user);

		await _repository.Received(1).BanAsync(AlphaId, _user.Id, Arg.Any<string>());
	}

	[TestMethod]
	public async Task HandleBanAsync_SyncFails_LogsSyncFailedInFailingGuild()
	{
		_repository.BanAsync(GammaId, _user.Id, Arg.Any<string>()).Returns(Result.Failure(Rejection));

		await _service.HandleBanAsync(AlphaId, _user);

		await _loggingService.Received(1).LogBanSyncFailed(GammaId, _user, "Alpha", "Missing Permissions");
	}

	[TestMethod]
	public async Task HandleBanAsync_SyncFailedEntryCannotBeLogged_DoesNotThrow()
	{
		_repository.BanAsync(GammaId, _user.Id, Arg.Any<string>()).Returns(Result.Failure(Rejection));
		_loggingService.LogBanSyncFailed(default, null!, null!, null!)
			.ThrowsAsyncForAnyArgs(new InvalidOperationException("Missing Access"));

		await _service.HandleBanAsync(AlphaId, _user);

		await _repository.Received(1).BanAsync(BetaId, _user.Id, Arg.Any<string>());
	}

	[TestMethod]
	public async Task HandleUnbanAsync_UnbanInConfiguredGuild_UnbansInAllOtherGuildsWithOrigin()
	{
		await _service.HandleUnbanAsync(AlphaId, _user);

		await _repository.Received(1).UnbanAsync(BetaId, _user.Id, "Unban Sync from Alpha");
		await _repository.Received(1).UnbanAsync(GammaId, _user.Id, "Unban Sync from Alpha");
	}

	[TestMethod]
	public async Task HandleUnbanAsync_SyncedUnbanEvent_LogsUnbanWithOrigin()
	{
		await _service.HandleUnbanAsync(AlphaId, _user);

		await _service.HandleUnbanAsync(BetaId, _user);

		await _loggingService.Received(1).LogUserUnbannedBySync(BetaId, _user, "Alpha");
	}

	[TestMethod]
	public async Task HandleUnbanAsync_SyncedUnbanEvent_DoesNotSyncAgain()
	{
		await _service.HandleUnbanAsync(AlphaId, _user);

		await _service.HandleUnbanAsync(BetaId, _user);

		await _repository.Received(2).UnbanAsync(Arg.Any<ulong>(), _user.Id, Arg.Any<string>());
	}

	[TestMethod]
	public async Task HandleUnbanAsync_UserNotBannedInTargetGuild_LogsNoFailure()
	{
		_repository.UnbanAsync(BetaId, _user.Id, Arg.Any<string>())
			.Returns(Result.Failure(new Error(IBanRepository.BanNotFoundCode, "Unknown Ban")));

		await _service.HandleUnbanAsync(AlphaId, _user);

		await _loggingService.DidNotReceiveWithAnyArgs().LogUnbanSyncFailed(default, null!, null!, null!);
	}

	[TestMethod]
	public async Task HandleUnbanAsync_SyncFails_LogsSyncFailedInFailingGuild()
	{
		_repository.UnbanAsync(GammaId, _user.Id, Arg.Any<string>()).Returns(Result.Failure(Rejection));

		await _service.HandleUnbanAsync(AlphaId, _user);

		await _loggingService.Received(1).LogUnbanSyncFailed(GammaId, _user, "Alpha", "Missing Permissions");
	}
}
