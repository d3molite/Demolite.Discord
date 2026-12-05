using Demolite.Discord.Images.Interfaces;
using Demolite.Discord.Images.Models;
using ImageMagick;

namespace Demolite.Discord.Images.Effects;

public sealed class SquooshingEffect(ISeamCarver carver) : ISquooshingEffect
{
	private const uint MaxWidth = 640;
	private const int FramesPerStrength = 10;
	private const uint FrameDelay = 5;
	private const int TicksPerSecond = 100;
	private const uint PlayOnce = 1;

	/// <summary>
	/// Replaces the still image with an animation. The first frame is the image scaled down to at most 640 pixels wide.
	/// Each following frame squeezes the frame before it once more by a twentieth of the scale in percent.
	/// The animation plays once with 50 ms per frame.
	/// </summary>
	public void Apply(LoadedImage image, int scale, int strength)
	{
		var current = image.Frames[0].Clone();
		ScaleDown(current);

		var frames = new List<IMagickImage<byte>> { current };

		for (var step = 0; step < strength * FramesPerStrength; step++)
		{
			current = current.Clone();
			carver.Squeeze(current, scale / 2.0 / FramesPerStrength);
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
