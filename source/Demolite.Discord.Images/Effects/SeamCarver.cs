using Demolite.Discord.Images.Interfaces;
using ImageMagick;

namespace Demolite.Discord.Images.Effects;

public sealed class SeamCarver : ISeamCarver
{
	/// <summary>
	/// Removes the percentage of the frame's width and height along the least noticeable pixel paths,
	/// then stretches the frame back to its original size.
	/// </summary>
	public void Squeeze(IMagickImage<byte> frame, double percent)
	{
		var size = new MagickGeometry(frame.Width, frame.Height) { IgnoreAspectRatio = true };
		var remaining = new Percentage(100 - percent);

		frame.LiquidRescale(remaining, remaining);
		frame.Resize(size);
	}
}
