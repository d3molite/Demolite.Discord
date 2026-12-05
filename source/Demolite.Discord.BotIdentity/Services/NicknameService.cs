using Demolite.Discord.BotIdentity.Interfaces;
using Demolite.Discord.Core.Configuration;
using Demolite.Discord.Logging.Interfaces;

namespace Demolite.Discord.BotIdentity.Services;

public sealed class NicknameService(
	GuildConfig[] guildConfigs,
	INicknameRepository repository,
	ILoggingService loggingService) : INicknameService
{
	/// <summary>
	/// Sets the configured nickname in every configured guild, or resets it where none is configured. Logs failures.
	/// </summary>
	public async Task ApplyNicknamesAsync()
	{
		foreach (var guild in guildConfigs)
		{
			if (string.IsNullOrWhiteSpace(guild.CustomNickname))
				await ResetNicknameAsync(guild.Id);
			else
				await SetNicknameAsync(guild.Id, guild.CustomNickname);
		}
	}

	private async Task SetNicknameAsync(ulong guildId, string nickname)
	{
		var result = await repository.SetNicknameAsync(guildId, nickname);

		if (!result.IsSuccess)
			await loggingService.LogNicknameFailed(guildId, nickname, result.Error!.Message);
	}

	private async Task ResetNicknameAsync(ulong guildId)
	{
		var result = await repository.ResetNicknameAsync(guildId);

		if (!result.IsSuccess)
			await loggingService.LogNicknameResetFailed(guildId, result.Error!.Message);
	}
}
