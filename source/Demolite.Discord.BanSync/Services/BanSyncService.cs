using Demolite.Core.Models;
using Demolite.Discord.BanSync.Helpers;
using Demolite.Discord.BanSync.Interfaces;
using Demolite.Discord.Core.Configuration;
using Demolite.Discord.Logging.Interfaces;
using NetCord;
using Serilog;

namespace Demolite.Discord.BanSync.Services;

public sealed class BanSyncService(
	Dictionary<ulong, GuildConfig> guildConfigs,
	IBanRepository repository,
	ILoggingService loggingService,
	TimeProvider timeProvider) : IBanSyncService
{
	private const int AuditLogReasonLimit = 512;

	private readonly ExpectedSyncEvents _expectedBans = new(timeProvider);
	private readonly ExpectedSyncEvents _expectedUnbans = new(timeProvider);

	/// <summary>
	/// Logs the ban and copies it to all other configured guilds, unless the ban is itself a synced ban.
	/// </summary>
	public async Task HandleBanAsync(ulong guildId, User user)
	{
		if (_expectedBans.TryTake(guildId, user.Id, out var syncOrigin))
		{
			await loggingService.LogUserBannedBySync(guildId, user, syncOrigin);
			return;
		}

		await loggingService.LogUserBanned(guildId, user);

		if (!guildConfigs.TryGetValue(guildId, out var origin))
			return;

		var originName = await GetGuildNameAsync(origin);
		var auditLogReason = CreateBanReason(originName, await GetBanReasonAsync(guildId, user.Id));

		foreach (var target in OtherGuilds(guildId))
			await SyncBanAsync(target.Id, user, originName, auditLogReason);
	}

	/// <summary>
	/// Logs the unban and copies it to all other configured guilds, unless the unban is itself a synced unban.
	/// </summary>
	public async Task HandleUnbanAsync(ulong guildId, User user)
	{
		if (_expectedUnbans.TryTake(guildId, user.Id, out var syncOrigin))
		{
			await loggingService.LogUserUnbannedBySync(guildId, user, syncOrigin);
			return;
		}

		await loggingService.LogUserUnbanned(guildId, user);

		if (!guildConfigs.TryGetValue(guildId, out var origin))
			return;

		var originName = await GetGuildNameAsync(origin);

		foreach (var target in OtherGuilds(guildId))
			await SyncUnbanAsync(target.Id, user, originName);
	}

	private async Task SyncBanAsync(ulong targetGuildId, User user, string originGuildName, string auditLogReason)
	{
		_expectedBans.Add(targetGuildId, user.Id, originGuildName);
		var result = await repository.BanAsync(targetGuildId, user.Id, auditLogReason);

		if (IsReportableFailure(result, _expectedBans, targetGuildId, user.Id))
			await LogFailureSafelyAsync(
				() => loggingService.LogBanSyncFailed(targetGuildId, user, originGuildName, result.Error!.Message));
	}

	private async Task SyncUnbanAsync(ulong targetGuildId, User user, string originGuildName)
	{
		_expectedUnbans.Add(targetGuildId, user.Id, originGuildName);
		var result = await repository.UnbanAsync(targetGuildId, user.Id, $"Unban Sync from {originGuildName}");

		if (IsReportableFailure(result, _expectedUnbans, targetGuildId, user.Id))
			await LogFailureSafelyAsync(
				() => loggingService.LogUnbanSyncFailed(targetGuildId, user, originGuildName, result.Error!.Message));
	}

	/// <summary>
	/// Tells whether the sync failed in a way worth logging. A failed sync no longer expects its event.
	/// A missing ban is not reported, because there was nothing to unban.
	/// </summary>
	private static bool IsReportableFailure(Result result, ExpectedSyncEvents expected, ulong guildId, ulong userId)
	{
		if (result.IsSuccess)
			return false;

		expected.Remove(guildId, userId);
		return result.Error!.Code != IBanRepository.BanNotFoundCode;
	}

	/// <summary>
	/// Writes the failure entry. If the entry cannot be logged either, the failure is only written to the console.
	/// </summary>
	private static async Task LogFailureSafelyAsync(Func<Task> logFailure)
	{
		try
		{
			await logFailure();
		}
		catch (Exception exception)
		{
			Log.Error(exception, "Could not log a ban sync failure");
		}
	}

	/// <summary>
	/// Returns the name of the guild in Discord, or the configured name when Discord cannot provide it.
	/// </summary>
	private async Task<string> GetGuildNameAsync(GuildConfig guild)
	{
		var result = await repository.GetGuildNameAsync(guild.Id);
		return result.IsSuccess ? result.Value! : guild.Name;
	}

	private async Task<string> GetBanReasonAsync(ulong guildId, ulong userId)
	{
		var result = await repository.GetBanReasonAsync(guildId, userId);
		return result.IsSuccess ? result.Value! : string.Empty;
	}

	/// <summary>
	/// Creates the audit log reason for a synced ban: the original guild, followed by the original reason if there is one.
	/// Cut off at the length Discord allows.
	/// </summary>
	private static string CreateBanReason(string originGuildName, string originalReason)
	{
		var reason = string.IsNullOrEmpty(originalReason)
			? $"Ban Sync from {originGuildName}"
			: $"Ban Sync from {originGuildName}: {originalReason}";

		return reason.Length > AuditLogReasonLimit ? reason[..AuditLogReasonLimit] : reason;
	}

	private IEnumerable<GuildConfig> OtherGuilds(ulong guildId) => guildConfigs.Values.Where(config => config.Id != guildId);
}
