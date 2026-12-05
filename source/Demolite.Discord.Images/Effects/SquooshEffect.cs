using Demolite.Discord.Images.Interfaces;
using Demolite.Discord.Images.Models;

namespace Demolite.Discord.Images.Effects;

public sealed class SquooshEffect(ISeamCarver carver) : ISquooshEffect
{
	private const int AnimationPasses = 2;

	/// <summary>
	/// Squeezes the image. Every pass removes half the scale in percent.
	/// Still images get one pass per strength. Animations get two passes per frame, the strength does not apply.
	/// </summary>
	public void Apply(LoadedImage image, int scale, int strength)
	{
		var percent = scale / 2.0;
		var passes = image.IsAnimated ? AnimationPasses : strength;

		foreach (var frame in image.Frames)
			for (var pass = 0; pass < passes; pass++)
				carver.Squeeze(frame, percent);
	}
}
