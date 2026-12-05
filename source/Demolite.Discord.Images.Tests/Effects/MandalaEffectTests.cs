using Demolite.Discord.Images.Effects;
using Demolite.Discord.Images.Models;
using ImageMagick;

namespace Demolite.Discord.Images.Tests.Effects;

[TestClass]
public class MandalaEffectTests
{
	private const int Side = 40;

	private readonly MandalaEffect _effect = new();

	[TestMethod]
	public void Apply_WideImage_CropsToSquareOfShorterSide()
	{
		using var image = Still(Noise(100, 60));

		_effect.Apply(image, 1);

		Assert.AreEqual(60u, image.Frames[0].Width);
		Assert.AreEqual(60u, image.Frames[0].Height);
	}

	[TestMethod]
	public void Apply_OddSide_CropsToEvenSquare()
	{
		using var image = Still(Noise(61, 71));

		_effect.Apply(image, 1);

		Assert.AreEqual(60u, image.Frames[0].Width);
		Assert.AreEqual(60u, image.Frames[0].Height);
	}

	[TestMethod]
	[DataRow(1)]
	[DataRow(2)]
	[DataRow(3)]
	[DataRow(4)]
	[DataRow(5)]
	[DataRow(6)]
	[DataRow(7)]
	[DataRow(8)]
	public void Apply_AnySlice_LooksTheSameWhenTurnedBy90Degrees(int slice)
	{
		using var image = Still(Noise(Side, Side));

		_effect.Apply(image, slice);

		using var turned = image.Frames[0].Clone();
		turned.Rotate(90);
		Assert.AreEqual(0, image.Frames[0].Compare(turned, ErrorMetric.Absolute));
	}

	[TestMethod]
	[DataRow(1)]
	[DataRow(2)]
	[DataRow(3)]
	[DataRow(4)]
	[DataRow(5)]
	[DataRow(6)]
	[DataRow(7)]
	[DataRow(8)]
	public void Apply_AnySlice_TopLeftQuarterIsMirroredAcrossItsDiagonal(int slice)
	{
		using var image = Still(Noise(Side, Side));

		_effect.Apply(image, slice);

		var pixels = PixelsOf(image.Frames[0]);
		for (var x = 0; x < Side / 2; x++)
		for (var y = 0; y < Side / 2; y++)
			Assert.AreEqual(pixels[x, y], pixels[y, x], $"Pixel ({x}, {y})");
	}

	[TestMethod]
	[DataRow(1, 15, 5)]
	[DataRow(2, 23, 5)]
	[DataRow(3, 35, 12)]
	[DataRow(4, 32, 23)]
	[DataRow(5, 23, 32)]
	[DataRow(6, 15, 32)]
	[DataRow(7, 3, 25)]
	[DataRow(8, 5, 15)]
	public void Apply_AnySlice_KeepsPixelsInsideTheSlice(int slice, int x, int y)
	{
		using var original = Noise(Side, Side);
		using var image = Still(original.Clone());

		_effect.Apply(image, slice);

		Assert.AreEqual(PixelsOf(original)[x, y], PixelsOf(image.Frames[0])[x, y]);
	}

	[TestMethod]
	public void Apply_Animation_KeepsFramesAndTiming()
	{
		var frames = new MagickImageCollection();
		for (var index = 0; index < 3; index++)
		{
			var frame = Noise(Side, Side, index);
			frame.AnimationDelay = 7;
			frames.Add(frame);
		}

		using var image = new LoadedImage(frames, "gif");

		_effect.Apply(image, 1);

		Assert.AreEqual(3, image.Frames.Count);
		Assert.IsTrue(image.Frames.All(frame => frame.AnimationDelay == 7 && frame.Width == Side));
	}

	private static LoadedImage Still(IMagickImage<byte> frame) => new(new MagickImageCollection { frame }, "png");

	/// <summary>
	/// Creates an image with random but repeatable pixel colors.
	/// </summary>
	private static MagickImage Noise(uint width, uint height, int seed = 42)
	{
		var random = new Random(seed);
		var image = new MagickImage(MagickColors.Black, width, height);
		using var pixels = image.GetPixels();

		for (var x = 0; x < width; x++)
		for (var y = 0; y < height; y++)
			pixels.SetPixel(x, y, [(byte)random.Next(256), (byte)random.Next(256), (byte)random.Next(256)]);

		return image;
	}

	/// <summary>
	/// Returns the colors of all pixels as text, indexed by x and y.
	/// </summary>
	private static string[,] PixelsOf(IMagickImage<byte> frame)
	{
		using var pixels = frame.GetPixels();
		var colors = new string[frame.Width, frame.Height];

		for (var x = 0; x < frame.Width; x++)
		for (var y = 0; y < frame.Height; y++)
			colors[x, y] = pixels.GetPixel(x, y).ToColor()!.ToString();

		return colors;
	}
}
