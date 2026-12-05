using Demolite.Discord.Images.Effects;
using Demolite.Discord.Images.Interfaces;
using Demolite.Discord.Images.Models;
using ImageMagick;
using NSubstitute;

namespace Demolite.Discord.Images.Tests.Effects;

[TestClass]
public class MemeEffectTests
{
	private const uint Border = 10;

	private static readonly MagickColor[] Colors = [MagickColors.Red, MagickColors.Lime, MagickColors.Blue, MagickColors.Yellow];

	private IMemeLayout _layout = null!;
	private MemeEffect _effect = null!;

	[TestInitialize]
	public void Initialize()
	{
		_layout = Substitute.For<IMemeLayout>();
		_layout.PanelsFor(Arg.Any<int>()).Returns(call => new MemeLayout(new Random(1)).PanelsFor(call.Arg<int>()));
		_effect = new MemeEffect(_layout);
	}

	[TestMethod]
	public void Apply_Grid2_PlacesPanelsOfTheLayoutInRowOrder()
	{
		_layout.PanelsFor(2).Returns([
			new MemePanel(MemeHalf.Left, MemeHalf.Right),
			new MemePanel(MemeHalf.Left, MemeHalf.MirroredLeft),
			new MemePanel(MemeHalf.MirroredRight, MemeHalf.Right),
			new MemePanel(MemeHalf.MirroredLeft, MemeHalf.MirroredRight)
		]);
		using var image = Still(ColorColumns());

		_effect.Apply(image, "donald", 2);

		CollectionAssert.AreEqual(new[] { "RLBY", "RLLR", "YBBY", "LRYB" }, PanelSignatures(image.Frames[0], 2));
	}

	[TestMethod]
	[DataRow(2)]
	[DataRow(3)]
	[DataRow(4)]
	public void Apply_AnyGrid_ArrangesPanelsWithBordersInSquareGrid(int grid)
	{
		using var image = Still(ColorColumns());

		_effect.Apply(image, "donald", grid);

		Assert.AreEqual((uint)((8 + 2 * Border) * grid), image.Frames[0].Width);
		Assert.AreEqual(0u, image.Frames[0].Height % (uint)grid);
	}

	[TestMethod]
	public void Apply_AnyGrid_SurroundsEachImageWithWhiteBorder()
	{
		using var image = Still(new MagickImage(MagickColors.Gray, 400, 200));

		_effect.Apply(image, "donald", 2);

		var frame = image.Frames[0];
		var cellWidth = frame.Width / 2;
		Assert.IsTrue(IsWhite(frame, 0, 0, Border, 200 + 2 * Border));
		Assert.IsTrue(IsWhite(frame, 0, 0, cellWidth * 2, Border));
		Assert.IsTrue(IsWhite(frame, cellWidth - Border, 0, 2 * Border, 200 + 2 * Border));
		Assert.IsTrue(IsWhite(frame, 0, 200 + Border, cellWidth, Border));
		Assert.IsFalse(IsWhite(frame, Border, Border, 400, 200));
	}

	[TestMethod]
	[DataRow(2)]
	[DataRow(3)]
	[DataRow(4)]
	public void Apply_WideImage_GridIsAtMost2000PixelsWide(int grid)
	{
		using var image = Still(new MagickImage(MagickColors.Gray, 2000, 200));

		_effect.Apply(image, "donald", grid);

		Assert.IsTrue(image.Frames[0].Width <= 2000);
		Assert.IsTrue(image.Frames[0].Width >= 2000 - 2 * grid);
	}

	[TestMethod]
	public void Apply_AnyText_DrawsDarkCaptionOnWhiteBarBelowEachImage()
	{
		using var image = Still(new MagickImage(MagickColors.Gray, 400, 200));

		_effect.Apply(image, "donald", 2);

		var frame = image.Frames[0];
		var cellWidth = frame.Width / 2;
		var cellHeight = frame.Height / 2;
		const uint barTop = 200 + 2 * Border;
		Assert.IsTrue(HasDarkPixel(frame, Border, barTop, 400, cellHeight - barTop));
		Assert.IsTrue(HasDarkPixel(frame, cellWidth + Border, cellHeight + barTop, 400, cellHeight - barTop));
	}

	[TestMethod]
	public void Apply_LongText_CaptionFitsBelowItsImage()
	{
		using var image = Still(new MagickImage(MagickColors.Gray, 1920, 1080));

		_effect.Apply(image, "WWWWWWWWWWWWWWWWWWWW", 4);

		var frame = image.Frames[0];
		var cellWidth = frame.Width / 4;
		var cellHeight = frame.Height / 4;
		var imageWidth = cellWidth - 2 * Border;
		var imageHeight = imageWidth * 1080 / 1920;
		var barTop = imageHeight + 2 * Border;
		Assert.IsFalse(HasDarkPixel(frame, Border, barTop, 2, cellHeight - barTop));
		Assert.IsFalse(HasDarkPixel(frame, Border + imageWidth - 2, barTop, 2, cellHeight - barTop));
	}

	[TestMethod]
	public void Apply_Animation_KeepsFramesTimingAndPanels()
	{
		var frames = new MagickImageCollection();
		for (var index = 0; index < 3; index++)
		{
			var frame = ColorColumns();
			frame.AnimationDelay = 7;
			frames.Add(frame);
		}

		using var image = new LoadedImage(frames, "gif");

		_effect.Apply(image, "donald", 3);

		Assert.AreEqual(3, image.Frames.Count);
		Assert.IsTrue(image.Frames.All(frame => frame.AnimationDelay == 7));
		_layout.Received(1).PanelsFor(3);
	}

	private static LoadedImage Still(IMagickImage<byte> frame) => new(new MagickImageCollection { frame }, "png");

	/// <summary>
	/// Creates an 8 by 4 image with pairs of red, lime, blue and yellow columns.
	/// </summary>
	private static MagickImage ColorColumns()
	{
		var image = new MagickImage(MagickColors.Black, 8, 4);
		using var pixels = image.GetPixels();

		for (var x = 0; x < 8; x++)
		for (var y = 0; y < 4; y++)
			pixels.SetPixel(x, y, Colors[x / 2].ToByteArray());

		return image;
	}

	/// <summary>
	/// Returns for each panel the first letter of the color in every second column, in row order.
	/// </summary>
	private static string[] PanelSignatures(IMagickImage<byte> frame, int grid)
	{
		using var pixels = frame.GetPixels();
		var cellWidth = (int)frame.Width / grid;
		var cellHeight = (int)frame.Height / grid;
		var border = (int)Border;

		return Enumerable.Range(0, grid * grid)
			.Select(index => string.Concat(new[] { 1, 3, 5, 7 }.Select(column =>
				LetterOf(pixels.GetPixel(
					index % grid * cellWidth + border + column,
					index / grid * cellHeight + border + 1).ToColor()!))))
			.ToArray();
	}

	private static char LetterOf(IMagickColor<byte> color)
		=> color.ToString() == MagickColors.Red.ToString() ? 'R'
			: color.ToString() == MagickColors.Lime.ToString() ? 'L'
			: color.ToString() == MagickColors.Blue.ToString() ? 'B'
			: color.ToString() == MagickColors.Yellow.ToString() ? 'Y'
			: '?';

	private static bool IsWhite(IMagickImage<byte> frame, uint x, uint y, uint width, uint height)
	{
		using var pixels = frame.GetPixels();

		for (var px = x; px < x + width; px++)
		for (var py = y; py < y + height; py++)
			if (pixels.GetPixel((int)px, (int)py).ToColor()!.ToString() != MagickColors.White.ToString())
				return false;

		return true;
	}

	private static bool HasDarkPixel(IMagickImage<byte> frame, uint x, uint y, uint width, uint height)
	{
		using var pixels = frame.GetPixels();

		for (var px = x; px < x + width; px++)
		for (var py = y; py < y + height; py++)
			if (pixels.GetPixel((int)px, (int)py).ToColor()!.R < 100)
				return true;

		return false;
	}
}
