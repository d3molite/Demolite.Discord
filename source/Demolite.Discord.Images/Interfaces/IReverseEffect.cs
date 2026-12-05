using Demolite.Discord.Images.Models;

namespace Demolite.Discord.Images.Interfaces;

public interface IReverseEffect
{
	/// <summary>
	/// Reverses the frame order. Each frame keeps its display time.
	/// </summary>
	public void Apply(LoadedImage image);
}
