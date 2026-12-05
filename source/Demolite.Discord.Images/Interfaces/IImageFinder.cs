using Demolite.Core.Models;
using Demolite.Discord.Images.Models;

namespace Demolite.Discord.Images.Interfaces;

public interface IImageFinder
{
	/// <summary>
	/// Finds the newest supported image in the last messages of the channel.
	/// </summary>
	public Task<Result<ImageSource>> FindAsync(ulong channelId);
}
