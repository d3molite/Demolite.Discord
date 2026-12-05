using Demolite.Discord.Images.Models;

namespace Demolite.Discord.Images.Interfaces;

public interface IMandalaEffect
{
	/// <summary>
	/// Builds a mandala on every frame from the slice, numbered 1 to 8 clockwise from the top.
	/// </summary>
	public void Apply(LoadedImage image, int slice);
}
