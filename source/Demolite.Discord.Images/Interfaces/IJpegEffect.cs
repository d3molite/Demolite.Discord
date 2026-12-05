using Demolite.Discord.Images.Models;

namespace Demolite.Discord.Images.Interfaces;

public interface IJpegEffect
{
	/// <summary>
	/// Makes every frame look badly compressed.
	/// </summary>
	public void Apply(LoadedImage image);
}
