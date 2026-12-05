using Demolite.Discord.Images.Interfaces;
using Demolite.Discord.Images.Models;
using ImageMagick;

namespace Demolite.Discord.Images.Effects;

public sealed class JpegEffect : IJpegEffect
{
	private const uint ShrinkDivisor = 4;
	private const uint JpegQuality = 1;
	private static readonly Percentage FullBrightness = new(100);
	private static readonly Percentage MoreSaturation = new(125);

	/// <summary>
	/// Makes every frame blurry, more saturated and full of JPEG artifacts. Frame timing stays the same.
	/// </summary>
	public void Apply(LoadedImage image)
	{
		foreach (var frame in image.Frames)
		{
			Blur(frame);
			frame.Modulate(FullBrightness, MoreSaturation);
			AddJpegArtifacts(frame);
		}
	}

	/// <summary>
	/// Scales the frame down to a quarter of its height and back to its exact size.
	/// </summary>
	private static void Blur(IMagickImage<byte> frame)
	{
		var size = new MagickGeometry(frame.Width, frame.Height) { IgnoreAspectRatio = true };

		frame.Resize(0, Math.Max(1, frame.Height / ShrinkDivisor));
		frame.Resize(size);
	}

	/// <summary>
	/// Encodes the frame as JPEG with the lowest quality and draws the result back onto it.
	/// </summary>
	private static void AddJpegArtifacts(IMagickImage<byte> frame)
	{
		using var encoder = frame.Clone();
		encoder.Quality = JpegQuality;

		using var compressed = new MagickImage(encoder.ToByteArray(MagickFormat.Jpeg));
		frame.Composite(compressed, CompositeOperator.Copy);
	}
}
