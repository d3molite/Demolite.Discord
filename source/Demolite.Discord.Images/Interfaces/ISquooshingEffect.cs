using Demolite.Discord.Images.Models;

namespace Demolite.Discord.Images.Interfaces;

public interface ISquooshingEffect
{
	/// <summary>
	/// Replaces the still image with an animation that squeezes it a little more in every frame.
	/// </summary>
	public void Apply(LoadedImage image, int scale, int strength);
}
