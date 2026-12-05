using Demolite.Core.Models;
using Demolite.Discord.Images.Models;

namespace Demolite.Discord.Images.Interfaces;

public interface IImageCommandService
{
	/// <summary>
	/// Runs the command on the newest image in the channel and returns the edited image.
	/// </summary>
	public Task<Result<EncodedImage>> RunAsync(ImageCommand command, ulong channelId);
}
