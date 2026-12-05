using Demolite.Core.Models;
using Demolite.Discord.Images.Models;

namespace Demolite.Discord.Images.Interfaces;

public interface IImageCommandService
{
	/// <summary>
	/// Runs the command on the newest image in the channel and returns the edited image.
	/// Squooshing is rebuilt with fewer frames until it fits the upload limit in bytes.
	/// </summary>
	public Task<Result<EncodedImage>> RunAsync(ImageCommand command, ulong channelId, long uploadLimit);
}
