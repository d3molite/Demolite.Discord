using Demolite.Discord.Images.Models;

namespace Demolite.Discord.Images.Interfaces;

public interface ISquooshingEffect
{
	/// <summary>
	/// Replaces the image with an animation built from its first frame that squeezes it a little more in every frame.
	/// Fewer frames per strength squeeze more per frame, so the last frame is squeezed by the same amount.
	/// </summary>
	public void Apply(LoadedImage image, int scale, int strength, int framesPerStrength);
}
