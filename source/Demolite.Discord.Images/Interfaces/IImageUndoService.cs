using Demolite.Core.Models;

namespace Demolite.Discord.Images.Interfaces;

public interface IImageUndoService
{
	/// <summary>
	/// Deletes the newest image the application posted as a command result in the last ten messages of the channel.
	/// </summary>
	public Task<Result> UndoAsync(ulong channelId, ulong applicationId);
}
