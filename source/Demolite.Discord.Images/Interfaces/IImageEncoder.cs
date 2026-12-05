using Demolite.Discord.Images.Models;

namespace Demolite.Discord.Images.Interfaces;

public interface IImageEncoder
{
	/// <summary>
	/// Encodes animations as GIF and still images in their source format, with WebP as PNG.
	/// </summary>
	public EncodedImage Encode(LoadedImage image);

	/// <summary>
	/// Encodes animations as GIF and still images in the forced format.
	/// </summary>
	public EncodedImage Encode(LoadedImage image, StillFormat stillFormat);
}
