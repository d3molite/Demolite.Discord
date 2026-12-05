using Demolite.Discord.Images.Models;

namespace Demolite.Discord.Images.Interfaces;

public interface IMemeEffect
{
	/// <summary>
	/// Replaces every frame with a grid of captioned panels built from the image halves and the text halves.
	/// </summary>
	public void Apply(LoadedImage image, string text, int grid);
}
