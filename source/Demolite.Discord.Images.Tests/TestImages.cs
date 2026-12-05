using ImageMagick;

namespace Demolite.Discord.Images.Tests;

public static class TestImages
{
	/// <summary>
	/// Creates a single colored still image of the size, encoded in the format.
	/// </summary>
	public static byte[] Still(uint width, uint height, MagickFormat format)
	{
		using var image = new MagickImage(MagickColors.Red, width, height);
		return image.ToByteArray(format);
	}

	/// <summary>
	/// Creates an animation with the number of frames of the size, encoded in the format.
	/// </summary>
	public static byte[] Animated(int frames, uint width, uint height, MagickFormat format)
	{
		using var collection = new MagickImageCollection();

		for (var index = 0; index < frames; index++)
		{
			var color = index % 2 == 0 ? MagickColors.Red : MagickColors.Blue;
			collection.Add(new MagickImage(color, width, height) { AnimationDelay = 10 });
		}

		return collection.ToByteArray(format);
	}
}
