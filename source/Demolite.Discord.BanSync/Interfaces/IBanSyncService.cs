using NetCord;

namespace Demolite.Discord.BanSync.Interfaces;

public interface IBanSyncService
{
	/// <summary>
	/// Logs the ban and copies it to all other configured guilds, unless the ban is itself a synced ban.
	/// </summary>
	Task HandleBanAsync(ulong guildId, User user);

	/// <summary>
	/// Logs the unban and copies it to all other configured guilds, unless the unban is itself a synced unban.
	/// </summary>
	Task HandleUnbanAsync(ulong guildId, User user);
}
