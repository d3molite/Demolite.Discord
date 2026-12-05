using Demolite.Discord.Images.Models;

namespace Demolite.Discord.Images.Interfaces;

public interface ISpeedEffect
{
	/// <summary>
	/// Divides the display time of every frame by the factor, leaving out frames that would be too short.
	/// </summary>
	public void Apply(LoadedImage image, double factor);
}
