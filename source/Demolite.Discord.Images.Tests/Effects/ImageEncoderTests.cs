using Demolite.Discord.Images.Effects;
using Demolite.Discord.Images.Models;
using ImageMagick;

namespace Demolite.Discord.Images.Tests.Effects;

[TestClass]
public class ImageEncoderTests
{
	private readonly ImageEncoder _encoder = new();

	[TestMethod]
	[DataRow("png", "png", MagickFormat.Png)]
	[DataRow("jpg", "jpg", MagickFormat.Jpeg)]
	[DataRow("jpeg", "jpg", MagickFormat.Jpeg)]
	[DataRow("bmp", "bmp", MagickFormat.Bmp)]
	[DataRow("gif", "gif", MagickFormat.Gif)]
	public void Encode_StillImage_KeepsFormat(string source, string extension, MagickFormat format)
	{
		using var image = Still(source);

		var encoded = _encoder.Encode(image);

		Assert.AreEqual(extension, encoded.Extension);
		Assert.AreEqual(format, FormatOf(encoded));
	}

	[TestMethod]
	public void Encode_StillWebp_ReturnsPng()
	{
		using var image = Still("webp");

		var encoded = _encoder.Encode(image);

		Assert.AreEqual("png", encoded.Extension);
		Assert.AreEqual(MagickFormat.Png, FormatOf(encoded));
	}

	[TestMethod]
	[DataRow("gif")]
	[DataRow("webp")]
	public void Encode_Animation_ReturnsGifWithAllFrames(string source)
	{
		using var image = Animated(source, 3);

		var encoded = _encoder.Encode(image);

		Assert.AreEqual("gif", encoded.Extension);
		using var frames = new MagickImageCollection(encoded.Data);
		Assert.AreEqual(3, frames.Count);
		Assert.AreEqual(MagickFormat.Gif, frames[0].Format);
	}

	[TestMethod]
	public void Encode_StillWithForcedFormat_ReturnsForcedFormat()
	{
		using var image = Still("png");

		var encoded = _encoder.Encode(image, StillFormat.Jpg);

		Assert.AreEqual("jpg", encoded.Extension);
		Assert.AreEqual(MagickFormat.Jpeg, FormatOf(encoded));
	}

	[TestMethod]
	public void Encode_AnimationWithForcedFormat_ReturnsGif()
	{
		using var image = Animated("gif", 2);

		var encoded = _encoder.Encode(image, StillFormat.Jpg);

		Assert.AreEqual("gif", encoded.Extension);
	}

	private static LoadedImage Still(string format)
		=> new(new MagickImageCollection { new MagickImage(MagickColors.Red, 4, 4) }, format);

	private static LoadedImage Animated(string format, int frames)
	{
		var collection = new MagickImageCollection();

		for (var index = 0; index < frames; index++)
			collection.Add(new MagickImage(index % 2 == 0 ? MagickColors.Red : MagickColors.Blue, 4, 4) { AnimationDelay = 10 });

		return new LoadedImage(collection, format);
	}

	private static MagickFormat FormatOf(EncodedImage encoded)
	{
		var info = new MagickImageInfo(encoded.Data);
		return info.Format;
	}
}
