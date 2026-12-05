using Demolite.Discord.Images.Interfaces;
using Demolite.Discord.Images.Models;
using ImageMagick;

namespace Demolite.Discord.Images.Effects;

public sealed class MandalaEffect : IMandalaEffect
{
	private enum Quarter
	{
		TopLeft,
		TopRight,
		BottomRight,
		BottomLeft
	}

	private static readonly Quarter[] Clockwise = [Quarter.TopLeft, Quarter.TopRight, Quarter.BottomRight, Quarter.BottomLeft];

	/// <summary>
	/// Builds a mandala on every frame from the slice, numbered 1 to 8 clockwise from the top.
	/// </summary>
	public void Apply(LoadedImage image, int slice)
	{
		foreach (var frame in image.Frames)
			BuildMandala(frame, slice);
	}

	/// <summary>
	/// Crops the frame to an even centered square, fills the slice's quarter with the slice and its mirror image,
	/// and rotates that quarter around the center into the other three quarters.
	/// </summary>
	private static void BuildMandala(IMagickImage<byte> frame, int slice)
	{
		var side = Math.Min(frame.Width, frame.Height) / 2 * 2;
		var half = side / 2;
		var quarter = QuarterOf(slice);

		CropCenteredSquare(frame, side);

		using var pattern = CropQuarter(frame, quarter, half);
		MirrorAcrossDiagonal(pattern, slice);
		Rotate(pattern, 360 - 90 * Array.IndexOf(Clockwise, quarter));

		for (var turns = 0; turns < Clockwise.Length; turns++)
		{
			using var rotated = pattern.Clone();
			Rotate(rotated, 90 * turns);

			var (x, y) = OffsetOf(Clockwise[turns], half);
			frame.Composite(rotated, x, y, CompositeOperator.Copy);
		}
	}

	private static void CropCenteredSquare(IMagickImage<byte> frame, uint side)
	{
		var x = (int)(frame.Width - side) / 2;
		var y = (int)(frame.Height - side) / 2;

		frame.Crop(new MagickGeometry(x, y, side, side));
		frame.ResetPage();
	}

	private static IMagickImage<byte> CropQuarter(IMagickImage<byte> frame, Quarter quarter, uint half)
	{
		var (x, y) = OffsetOf(quarter, half);
		var pattern = frame.Clone();

		pattern.Crop(new MagickGeometry(x, y, half, half));
		pattern.ResetPage();
		return pattern;
	}

	private static void Rotate(IMagickImage<byte> image, int degrees)
	{
		if (degrees % 360 == 0)
			return;

		image.Rotate(degrees % 360);
		image.ResetPage();
	}

	/// <summary>
	/// Replaces the half of the quarter outside the slice with the slice mirrored across the quarter's diagonal.
	/// </summary>
	private static void MirrorAcrossDiagonal(IMagickImage<byte> quarter, int slice)
	{
		var size = (int)quarter.Width;
		var last = size - 1;
		using var pixels = quarter.GetPixels();
		var channels = (int)pixels.Channels;
		var source = pixels.ToArray()!;
		var target = (byte[])source.Clone();

		for (var x = 0; x < size; x++)
		for (var y = 0; y < size; y++)
		{
			if (IsInSlice(slice, x, y, last))
				continue;

			var (partnerX, partnerY) = UsesMainDiagonal(slice) ? (y, x) : (last - y, last - x);
			Array.Copy(source, (partnerY * size + partnerX) * channels, target, (y * size + x) * channels, channels);
		}

		pixels.SetPixels(target);
	}

	/// <summary>
	/// Returns whether the pixel of the quarter belongs to the slice. Pixels on the diagonal belong to both halves.
	/// </summary>
	private static bool IsInSlice(int slice, int x, int y, int last) => slice switch
	{
		1 or 4 => x >= y,
		5 or 8 => x <= y,
		2 or 7 => x + y <= last,
		_ => x + y >= last
	};

	/// <summary>
	/// Returns whether the quarter's diagonal toward the center runs from top left to bottom right.
	/// </summary>
	private static bool UsesMainDiagonal(int slice) => slice is 1 or 4 or 5 or 8;

	private static Quarter QuarterOf(int slice) => slice switch
	{
		1 or 8 => Quarter.TopLeft,
		2 or 3 => Quarter.TopRight,
		4 or 5 => Quarter.BottomRight,
		6 or 7 => Quarter.BottomLeft,
		_ => throw new ArgumentOutOfRangeException(nameof(slice), slice, "The slice must be between 1 and 8.")
	};

	private static (int X, int Y) OffsetOf(Quarter quarter, uint half) => quarter switch
	{
		Quarter.TopLeft => (0, 0),
		Quarter.TopRight => ((int)half, 0),
		Quarter.BottomRight => ((int)half, (int)half),
		_ => (0, (int)half)
	};
}
