using Demolite.Discord.Images.Models;

namespace Demolite.Discord.Images.Interfaces;

public interface IMirrorEffect
{
	/// <summary>
	/// Mirrors one half of every frame onto the other half.
	/// </summary>
	public void Apply(LoadedImage image, MirrorDirection direction);
}
