using Demolite.Discord.Images.Interfaces;
using Demolite.Discord.Images.Models;
using ImageMagick;

namespace Demolite.Discord.Images.Effects;

public sealed class ImageEncoder : IImageEncoder
{
	/// <summary>
	/// Encodes animations as GIF and still images in their source format, with WebP as PNG.
	/// </summary>
	public EncodedImage Encode(LoadedImage image)
		=> image.IsAnimated ? EncodeGif(image) : EncodeStill(image, SourceFormatOf(image.Format));

	/// <summary>
	/// Encodes animations as GIF and still images in the forced format.
	/// </summary>
	public EncodedImage Encode(LoadedImage image, StillFormat stillFormat)
		=> image.IsAnimated ? EncodeGif(image) : EncodeStill(image, ForcedFormatOf(stillFormat));

	private static EncodedImage EncodeGif(LoadedImage image)
		=> new(image.Frames.ToByteArray(MagickFormat.Gif), "gif");

	private static EncodedImage EncodeStill(LoadedImage image, (MagickFormat Format, string Extension) target)
		=> new(image.Frames[0].ToByteArray(target.Format), target.Extension);

	/// <summary>
	/// Returns the output format for a still image of the source format.
	/// </summary>
	private static (MagickFormat, string) SourceFormatOf(string format) => format switch
	{
		"jpg" or "jpeg" => (MagickFormat.Jpeg, "jpg"),
		"bmp" => (MagickFormat.Bmp, "bmp"),
		"gif" => (MagickFormat.Gif, "gif"),
		_ => (MagickFormat.Png, "png")
	};

	private static (MagickFormat, string) ForcedFormatOf(StillFormat format) => format switch
	{
		StillFormat.Jpg => (MagickFormat.Jpeg, "jpg"),
		_ => (MagickFormat.Png, "png")
	};
}
