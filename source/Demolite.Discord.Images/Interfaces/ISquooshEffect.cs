using Demolite.Discord.Images.Models;

namespace Demolite.Discord.Images.Interfaces;

public interface ISquooshEffect
{
	/// <summary>
	/// Squeezes the image with content aware scaling. Still images get one pass per strength, animations two per frame.
	/// </summary>
	public void Apply(LoadedImage image, int scale, int strength);
}
