using Demolite.Discord.Images.Effects;
using Demolite.Discord.Images.Models;
using ImageMagick;

namespace Demolite.Discord.Images.Tests.Effects;

[TestClass]
public class MirrorEffectTests
{
	private static readonly MagickColor[] Colors = [MagickColors.Red, MagickColors.Lime, MagickColors.Blue, MagickColors.Yellow];

	private readonly MirrorEffect _effect = new();

	[TestMethod]
	public void Apply_LeftToRight_MirrorsLeftHalfOntoRightHalf()
	{
		using var image = Still(Columns(4));

		_effect.Apply(image, MirrorDirection.LeftToRight);

		AssertColumns(image.Frames[0], Colors[0], Colors[1], Colors[1], Colors[0]);
	}

	[TestMethod]
	public void Apply_RightToLeft_MirrorsRightHalfOntoLeftHalf()
	{
		using var image = Still(Columns(4));

		_effect.Apply(image, MirrorDirection.RightToLeft);

		AssertColumns(image.Frames[0], Colors[3], Colors[2], Colors[2], Colors[3]);
	}

	[TestMethod]
	public void Apply_TopToBottom_MirrorsTopHalfOntoBottomHalf()
	{
		using var image = Still(Rows(4));

		_effect.Apply(image, MirrorDirection.TopToBottom);

		AssertRows(image.Frames[0], Colors[0], Colors[1], Colors[1], Colors[0]);
	}

	[TestMethod]
	public void Apply_BottomToTop_MirrorsBottomHalfOntoTopHalf()
	{
		using var image = Still(Rows(4));

		_effect.Apply(image, MirrorDirection.BottomToTop);

		AssertRows(image.Frames[0], Colors[3], Colors[2], Colors[2], Colors[3]);
	}

	[TestMethod]
	public void Apply_OddWidth_MirroredHalfReachesTheEdge()
	{
		using var image = Still(Columns(3));

		_effect.Apply(image, MirrorDirection.LeftToRight);

		AssertColumns(image.Frames[0], Colors[0], Colors[1], Colors[0]);
	}

	[TestMethod]
	public void Apply_Animation_MirrorsEveryFrame()
	{
		using var image = new LoadedImage(new MagickImageCollection { Columns(4), Columns(4) }, "gif");

		_effect.Apply(image, MirrorDirection.LeftToRight);

		foreach (var frame in image.Frames)
			AssertColumns(frame, Colors[0], Colors[1], Colors[1], Colors[0]);
	}

	[TestMethod]
	public void Apply_AnyDirection_KeepsSize()
	{
		using var image = Still(Columns(4));

		_effect.Apply(image, MirrorDirection.LeftToRight);

		Assert.AreEqual(4u, image.Frames[0].Width);
		Assert.AreEqual(2u, image.Frames[0].Height);
	}

	private static LoadedImage Still(MagickImage frame) => new(new MagickImageCollection { frame }, "png");

	/// <summary>
	/// Creates an image with one colored column per color, two pixels high.
	/// </summary>
	private static MagickImage Columns(int count)
	{
		var image = new MagickImage(MagickColors.Black, (uint)count, 2);
		using var pixels = image.GetPixels();

		for (var x = 0; x < count; x++)
		for (var y = 0; y < 2; y++)
			pixels.SetPixel(x, y, Colors[x].ToByteArray());

		return image;
	}

	/// <summary>
	/// Creates an image with one colored row per color, two pixels wide.
	/// </summary>
	private static MagickImage Rows(int count)
	{
		var image = new MagickImage(MagickColors.Black, 2, (uint)count);
		using var pixels = image.GetPixels();

		for (var y = 0; y < count; y++)
		for (var x = 0; x < 2; x++)
			pixels.SetPixel(x, y, Colors[y].ToByteArray());

		return image;
	}

	private static void AssertColumns(IMagickImage<byte> frame, params MagickColor[] expected)
	{
		using var pixels = frame.GetPixels();
		var actual = expected.Select((_, x) => pixels.GetPixel(x, 0).ToColor()!.ToString()).ToArray();
		CollectionAssert.AreEqual(expected.Select(color => color.ToString()).ToArray(), actual);
	}

	private static void AssertRows(IMagickImage<byte> frame, params MagickColor[] expected)
	{
		using var pixels = frame.GetPixels();
		var actual = expected.Select((_, y) => pixels.GetPixel(0, y).ToColor()!.ToString()).ToArray();
		CollectionAssert.AreEqual(expected.Select(color => color.ToString()).ToArray(), actual);
	}
}
