using Demolite.Core.Models;
using Demolite.Discord.Images.Models;

namespace Demolite.Discord.Images.Interfaces;

public interface IImageLoader
{
	/// <summary>
	/// Downloads and reads the image within the size and frame limits.
	/// </summary>
	public Task<Result<LoadedImage>> LoadAsync(ImageSource source);
}
