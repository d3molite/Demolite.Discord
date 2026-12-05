using Demolite.Discord.Images.Models;

namespace Demolite.Discord.Images.Interfaces;

public interface IMemeLayout
{
	/// <summary>
	/// Returns the panels of the grid in row order: the fixed panels first, then panels picked at random.
	/// </summary>
	public IReadOnlyList<MemePanel> PanelsFor(int grid);
}
