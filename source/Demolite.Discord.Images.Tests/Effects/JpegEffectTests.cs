using Demolite.Discord.Images.Effects;
using Demolite.Discord.Images.Models;
using ImageMagick;
using ImageMagick.Colors;

namespace Demolite.Discord.Images.Tests.Effects;

[TestClass]
public class JpegEffectTests
{
	private readonly JpegEffect _effect = new();

	[TestMethod]
	public void Apply_AnyImage_KeepsSize()
	{
		using var image = Still(Checkerboard(64, 48));

		_effect.Apply(image);

		Assert.AreEqual(64u, image.Frames[0].Width);
		Assert.AreEqual(48u, image.Frames[0].Height);
	}

	[TestMethod]
	public void Apply_MutedColor_IncreasesSaturation()
	{
		using var image = Still(new MagickImage(new MagickColor(150, 100, 100), 64, 64));
		var before = SaturationAt(image.Frames[0]);

		_effect.Apply(image);

		Assert.IsTrue(SaturationAt(image.Frames[0]) > before);
	}

	[TestMethod]
	public void Apply_DetailedImage_DegradesImage()
	{
		using var original = Checkerboard(64, 64);
		using var image = Still(original.Clone());

		_effect.Apply(image);

		Assert.IsTrue(original.Compare(image.Frames[0], ErrorMetric.RootMeanSquared) > 0.1);
	}

	[TestMethod]
	public void Apply_Animation_DegradesEveryFrameAndKeepsTiming()
	{
		using var original = Checkerboard(32, 32);
		var frames = new MagickImageCollection();

		for (var index = 0; index < 3; index++)
		{
			var frame = (MagickImage)original.Clone();
			frame.AnimationDelay = 7;
			frames.Add(frame);
		}

		using var image = new LoadedImage(frames, "gif");

		_effect.Apply(image);

		Assert.AreEqual(3, image.Frames.Count);
		Assert.IsTrue(image.Frames.All(frame => frame.AnimationDelay == 7));
		Assert.IsTrue(image.Frames.All(frame => original.Compare(frame, ErrorMetric.RootMeanSquared) > 0.1));
	}

	private static LoadedImage Still(IMagickImage<byte> frame) => new(new MagickImageCollection { frame }, "png");

	/// <summary>
	/// Creates a black and white checkerboard with one pixel squares.
	/// </summary>
	private static MagickImage Checkerboard(uint width, uint height)
	{
		var image = new MagickImage(MagickColors.White, width, height);
		using var pixels = image.GetPixels();

		for (var x = 0; x < width; x++)
		for (var y = 0; y < height; y++)
			if ((x + y) % 2 == 0)
				pixels.SetPixel(x, y, MagickColors.Black.ToByteArray());

		return image;
	}

	/// <summary>
	/// Returns the saturation of the center pixel.
	/// </summary>
	private static double SaturationAt(IMagickImage<byte> frame)
	{
		using var pixels = frame.GetPixels();
		var color = pixels.GetPixel((int)frame.Width / 2, (int)frame.Height / 2).ToColor()!;
		return ColorHSL.FromMagickColor(color)!.Saturation;
	}
}
