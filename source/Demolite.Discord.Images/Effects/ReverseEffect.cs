using Demolite.Discord.Images.Interfaces;
using Demolite.Discord.Images.Models;

namespace Demolite.Discord.Images.Effects;

public sealed class ReverseEffect : IReverseEffect
{
	/// <summary>
	/// Reverses the frame order. Each frame keeps its display time.
	/// </summary>
	public void Apply(LoadedImage image) => image.Frames.Reverse();
}
