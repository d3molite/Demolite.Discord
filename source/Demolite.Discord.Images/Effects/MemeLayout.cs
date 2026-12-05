using Demolite.Discord.Images.Interfaces;
using Demolite.Discord.Images.Models;

namespace Demolite.Discord.Images.Effects;

public sealed class MemeLayout(Random random) : IMemeLayout
{
	private static readonly MemeHalf[] Halves = Enum.GetValues<MemeHalf>();

	private static readonly MemePanel[] FixedPanels =
	[
		new(MemeHalf.Left, MemeHalf.Right),
		new(MemeHalf.Left, MemeHalf.Left),
		new(MemeHalf.Right, MemeHalf.Right),
		new(MemeHalf.Left, MemeHalf.MirroredLeft),
		new(MemeHalf.MirroredRight, MemeHalf.Right)
	];

	private static readonly MemePanel[] OtherPanels =
	[
		..Halves.SelectMany(left => Halves.Select(right => new MemePanel(left, right))).Except(FixedPanels)
	];

	/// <summary>
	/// Returns the panels of the grid in row order.
	/// Grid 2 shows four fixed panels. Grids 3 and 4 show five fixed panels, then other panels in random order.
	/// </summary>
	public IReadOnlyList<MemePanel> PanelsFor(int grid)
	{
		if (grid == 2)
			return [FixedPanels[0], FixedPanels[1], FixedPanels[3], FixedPanels[4]];

		var others = OtherPanels.ToArray();
		random.Shuffle(others);

		return [..FixedPanels, ..others.Take(grid * grid - FixedPanels.Length)];
	}
}
