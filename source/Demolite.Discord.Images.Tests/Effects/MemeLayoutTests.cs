using Demolite.Discord.Images.Effects;
using Demolite.Discord.Images.Models;

namespace Demolite.Discord.Images.Tests.Effects;

[TestClass]
public class MemeLayoutTests
{
	private static readonly MemePanel A = new(MemeHalf.Left, MemeHalf.Right);
	private static readonly MemePanel B = new(MemeHalf.Left, MemeHalf.Left);
	private static readonly MemePanel C = new(MemeHalf.Right, MemeHalf.Right);
	private static readonly MemePanel D = new(MemeHalf.Left, MemeHalf.MirroredLeft);
	private static readonly MemePanel E = new(MemeHalf.MirroredRight, MemeHalf.Right);

	private readonly MemeLayout _layout = new(new Random(7));

	[TestMethod]
	public void PanelsFor_Grid2_ReturnsFixedTwoByTwoPanels()
	{
		CollectionAssert.AreEqual(new[] { A, B, D, E }, _layout.PanelsFor(2).ToArray());
	}

	[TestMethod]
	public void PanelsFor_Grid3_StartsWithFiveFixedPanelsThenFourOthers()
	{
		var panels = _layout.PanelsFor(3);

		Assert.AreEqual(9, panels.Count);
		CollectionAssert.AreEqual(new[] { A, B, C, D, E }, panels.Take(5).ToArray());
		CollectionAssert.AllItemsAreUnique(panels.ToArray());
	}

	[TestMethod]
	public void PanelsFor_Grid4_StartsWithFiveFixedPanelsThenAllOthers()
	{
		var panels = _layout.PanelsFor(4);

		Assert.AreEqual(16, panels.Count);
		CollectionAssert.AreEqual(new[] { A, B, C, D, E }, panels.Take(5).ToArray());
		CollectionAssert.AllItemsAreUnique(panels.ToArray());
	}

	[TestMethod]
	public void PanelsFor_Grid3_PicksOthersAtRandom()
	{
		var picks = Enumerable.Range(0, 20)
			.Select(seed => string.Join(',', new MemeLayout(new Random(seed)).PanelsFor(3).Skip(5)))
			.Distinct()
			.Count();

		Assert.IsTrue(picks > 1);
	}
}
