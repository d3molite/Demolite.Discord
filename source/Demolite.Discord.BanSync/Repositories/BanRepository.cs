using Demolite.Core.Models;
using Demolite.Discord.BanSync.Interfaces;
using NetCord.Rest;

namespace Demolite.Discord.BanSync.Repositories;

public sealed class BanRepository(RestClient restClient) : IBanRepository
{
	private const int UnknownBanErrorCode = 10026;

	/// <summary>
	/// Reads the name of the guild in Discord.
	/// </summary>
	public async Task<Result<string>> GetGuildNameAsync(ulong guildId)
	{
		try
		{
			var guild = await restClient.GetGuildAsync(guildId);
			return Result<string>.Success(guild.Name);
		}
		catch (RestException exception)
		{
			return Result<string>.Failure(Rejected(exception));
		}
	}

	/// <summary>
	/// Reads the reason of the user's ban in the guild. Returns an empty text when the ban has no reason.
	/// </summary>
	public async Task<Result<string>> GetBanReasonAsync(ulong guildId, ulong userId)
	{
		try
		{
			var ban = await restClient.GetGuildBanAsync(guildId, userId);
			return Result<string>.Success(ban.Reason ?? string.Empty);
		}
		catch (RestException exception)
		{
			return Result<string>.Failure(Rejected(exception));
		}
	}

	/// <summary>
	/// Bans the user in the guild without deleting messages. Fails when Discord rejects the request.
	/// </summary>
	public async Task<Result> BanAsync(ulong guildId, ulong userId, string auditLogReason)
	{
		try
		{
			await restClient.BanGuildUserAsync(guildId, userId, 0, AuditLog(auditLogReason));
			return Result.Success();
		}
		catch (RestException exception)
		{
			return Result.Failure(Rejected(exception));
		}
	}

	/// <summary>
	/// Unbans the user in the guild. Fails with <see cref="IBanRepository.BanNotFoundCode" /> when the user is not banned there.
	/// </summary>
	public async Task<Result> UnbanAsync(ulong guildId, ulong userId, string auditLogReason)
	{
		try
		{
			await restClient.UnbanGuildUserAsync(guildId, userId, AuditLog(auditLogReason));
			return Result.Success();
		}
		catch (RestException exception) when (exception.Error?.Code == UnknownBanErrorCode)
		{
			return Result.Failure(new Error(IBanRepository.BanNotFoundCode, exception.Message, exception));
		}
		catch (RestException exception)
		{
			return Result.Failure(Rejected(exception));
		}
	}

	private static RestRequestProperties AuditLog(string reason) => new() { AuditLogReason = reason };

	private static Error Rejected(RestException exception) => new("Discord.Rejected", exception.Message, exception);
}
