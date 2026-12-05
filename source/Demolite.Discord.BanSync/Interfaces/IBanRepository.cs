using Demolite.Core.Models;

namespace Demolite.Discord.BanSync.Interfaces;

public interface IBanRepository
{
	/// <summary>
	/// The error code returned when the user is not banned in the guild.
	/// </summary>
	public const string BanNotFoundCode = "Ban.NotFound";

	/// <summary>
	/// Reads the name of the guild in Discord.
	/// </summary>
	Task<Result<string>> GetGuildNameAsync(ulong guildId);

	/// <summary>
	/// Reads the reason of the user's ban in the guild. Returns an empty text when the ban has no reason.
	/// </summary>
	Task<Result<string>> GetBanReasonAsync(ulong guildId, ulong userId);

	/// <summary>
	/// Bans the user in the guild without deleting messages. Fails when Discord rejects the request.
	/// </summary>
	Task<Result> BanAsync(ulong guildId, ulong userId, string auditLogReason);

	/// <summary>
	/// Unbans the user in the guild. Fails with <see cref="BanNotFoundCode" /> when the user is not banned there.
	/// </summary>
	Task<Result> UnbanAsync(ulong guildId, ulong userId, string auditLogReason);
}
