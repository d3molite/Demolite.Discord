using Demolite.Core.Models;
using Demolite.Discord.BotIdentity.Interfaces;
using Demolite.Discord.BotIdentity.Services;
using Demolite.Discord.Core.Configuration;
using Demolite.Discord.Logging.Interfaces;
using NSubstitute;

namespace Demolite.Discord.BotIdentity.Tests.Services;

[TestClass]
public class NicknameServiceTests
{
	private const ulong NamedGuildId = 1;
	private const ulong UnnamedGuildId = 2;

	private static readonly Error Rejection = new("Discord.Rejected", "Missing Permissions");

	private INicknameRepository _repository = null!;
	private ILoggingService _loggingService = null!;
	private NicknameService _service = null!;

	[TestInitialize]
	public void Initialize()
	{
		_repository = Substitute.For<INicknameRepository>();
		_loggingService = Substitute.For<ILoggingService>();

		_repository.SetNicknameAsync(default, null!).ReturnsForAnyArgs(Result.Success());
		_repository.ResetNicknameAsync(default).ReturnsForAnyArgs(Result.Success());

		GuildConfig[] guildConfigs =
		[
			new() { Id = NamedGuildId, Name = "Named", CustomNickname = "Guard" },
			new() { Id = UnnamedGuildId, Name = "Unnamed" }
		];

		_service = new NicknameService(guildConfigs, _repository, _loggingService);
	}

	[TestMethod]
	public async Task ApplyNicknamesAsync_GuildWithNickname_SetsNickname()
	{
		await _service.ApplyNicknamesAsync();

		await _repository.Received(1).SetNicknameAsync(NamedGuildId, "Guard");
	}

	[TestMethod]
	public async Task ApplyNicknamesAsync_GuildWithoutNickname_ResetsNickname()
	{
		await _service.ApplyNicknamesAsync();

		await _repository.Received(1).ResetNicknameAsync(UnnamedGuildId);
	}

	[TestMethod]
	public async Task ApplyNicknamesAsync_SettingFails_LogsNicknameFailed()
	{
		_repository.SetNicknameAsync(NamedGuildId, "Guard").Returns(Result.Failure(Rejection));

		await _service.ApplyNicknamesAsync();

		await _loggingService.Received(1).LogNicknameFailed(NamedGuildId, "Guard", "Missing Permissions");
	}

	[TestMethod]
	public async Task ApplyNicknamesAsync_ResetFails_LogsNicknameResetFailed()
	{
		_repository.ResetNicknameAsync(UnnamedGuildId).Returns(Result.Failure(Rejection));

		await _service.ApplyNicknamesAsync();

		await _loggingService.Received(1).LogNicknameResetFailed(UnnamedGuildId, "Missing Permissions");
	}

	[TestMethod]
	public async Task ApplyNicknamesAsync_FirstGuildFails_StillAppliesOtherGuilds()
	{
		_repository.SetNicknameAsync(NamedGuildId, "Guard").Returns(Result.Failure(Rejection));

		await _service.ApplyNicknamesAsync();

		await _repository.Received(1).ResetNicknameAsync(UnnamedGuildId);
	}
}
