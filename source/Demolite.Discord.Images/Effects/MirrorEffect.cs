using Demolite.Discord.Images.Interfaces;
using Demolite.Discord.Images.Models;
using ImageMagick;

namespace Demolite.Discord.Images.Effects;

public sealed class MirrorEffect : IMirrorEffect
{
	/// <summary>
	/// Mirrors one half of every frame onto the other half. The mirrored half always ends at the far edge.
	/// </summary>
	public void Apply(LoadedImage image, MirrorDirection direction)
	{
		foreach (var frame in image.Frames)
			MirrorFrame(frame, direction);
	}

	/// <summary>
	/// Copies the source half, flips it and draws it over the opposite half.
	/// </summary>
	private static void MirrorFrame(IMagickImage<byte> frame, MirrorDirection direction)
	{
		var (source, target) = HalvesOf(frame.Width, frame.Height, direction);

		using var half = frame.Clone();
		half.Crop(source);
		half.ResetPage();

		if (IsHorizontal(direction))
			half.Flop();
		else
			half.Flip();

		frame.Composite(half, target.X, target.Y, CompositeOperator.Copy);
	}

	/// <summary>
	/// Returns the area that is copied and the position it is drawn at.
	/// </summary>
	private static (MagickGeometry Source, MagickGeometry Target) HalvesOf(uint width, uint height, MirrorDirection direction)
	{
		var halfWidth = width / 2;
		var halfHeight = height / 2;
		var farX = (int)(width - halfWidth);
		var farY = (int)(height - halfHeight);

		return direction switch
		{
			MirrorDirection.LeftToRight => (new MagickGeometry(0, 0, halfWidth, height), new MagickGeometry(farX, 0, 0, 0)),
			MirrorDirection.RightToLeft => (new MagickGeometry(farX, 0, halfWidth, height), new MagickGeometry(0, 0, 0, 0)),
			MirrorDirection.TopToBottom => (new MagickGeometry(0, 0, width, halfHeight), new MagickGeometry(0, farY, 0, 0)),
			MirrorDirection.BottomToTop => (new MagickGeometry(0, farY, width, halfHeight), new MagickGeometry(0, 0, 0, 0)),
			_ => throw new ArgumentOutOfRangeException(nameof(direction), direction, null)
		};
	}

	private static bool IsHorizontal(MirrorDirection direction)
		=> direction is MirrorDirection.LeftToRight or MirrorDirection.RightToLeft;
}
