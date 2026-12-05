using Demolite.Discord.Images.Interfaces;
using Demolite.Discord.Images.Models;
using ImageMagick;

namespace Demolite.Discord.Images.Effects;

public sealed class SquooshingEffect(ISeamCarver carver) : ISquooshingEffect
{
	private const uint MaxWidth = 640;
	private const double TotalPercentPerScaleAndStrength = 2.0;
	private const uint FrameDelay = 5;
	private const int TicksPerSecond = 100;
	private const uint PlayOnce = 1;

	/// <summary>
	/// Replaces the image with an animation. The first frame is the first frame of the image scaled down to at most 640 pixels wide.
	/// Each following frame squeezes the frame before it once more by scale × 2 ÷ framesPerStrength percent.
	/// The animation plays once with 50 ms per frame.
	/// </summary>
	public void Apply(LoadedImage image, int scale, int strength, int framesPerStrength)
	{
		var current = image.Frames[0].Clone();
		ScaleDown(current);

		var frames = new List<IMagickImage<byte>> { current };
		var percentPerPass = scale * TotalPercentPerScaleAndStrength / framesPerStrength;

		for (var step = 0; step < strength * framesPerStrength; step++)
		{
			current = current.Clone();
			carver.Squeeze(current, percentPerPass);
			frames.Add(current);
		}

		ReplaceFrames(image.Frames, frames);
	}

	private static void ScaleDown(IMagickImage<byte> frame)
	{
		if (frame.Width > MaxWidth)
			frame.Resize(MaxWidth, 0);
	}

	/// <summary>
	/// Replaces the frames with the animation frames, sets their timing and lets the animation play once.
	/// </summary>
	private static void ReplaceFrames(MagickImageCollection target, List<IMagickImage<byte>> frames)
	{
		var old = target.ToList();
		target.Clear();
		old.ForEach(frame => frame.Dispose());

		foreach (var frame in frames)
		{
			frame.AnimationDelay = FrameDelay;
			frame.AnimationTicksPerSecond = TicksPerSecond;
			frame.AnimationIterations = PlayOnce;
			target.Add(frame);
		}
	}
}
