using Demolite.Discord.Images.Models;
using ImageMagick;

namespace Demolite.Discord.Images.Tests.Effects;

public static class TestAnimations
{
	/// <summary>
	/// Creates an animation with one frame per display time in hundredths of a second.
	/// Each frame is marked with its index in the red channel.
	/// </summary>
	public static LoadedImage Create(uint[] delays)
	{
		var frames = new MagickImageCollection();

		for (var index = 0; index < delays.Length; index++)
		{
			var marker = new MagickColor((byte)index, 0, 0);
			frames.Add(new MagickImage(marker, 2, 2) { AnimationDelay = delays[index], AnimationTicksPerSecond = 100 });
		}

		return new LoadedImage(frames, "gif");
	}

	/// <summary>
	/// Returns the index marker of every frame, in frame order.
	/// </summary>
	public static int[] MarkersOf(LoadedImage image)
		=> image.Frames.Select(frame =>
		{
			using var pixels = frame.GetPixels();
			return (int)pixels.GetPixel(0, 0).ToColor()!.R;
		}).ToArray();
}
