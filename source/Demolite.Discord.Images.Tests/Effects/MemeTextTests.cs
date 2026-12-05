using Demolite.Discord.Images.Effects;
using Demolite.Discord.Images.Models;

namespace Demolite.Discord.Images.Tests.Effects;

[TestClass]
public class MemeTextTests
{
	[TestMethod]
	public void Split_EvenLength_SplitsInTheMiddle()
	{
		Assert.AreEqual(("don", "ald"), MemeText.Split("donald"));
	}

	[TestMethod]
	public void Split_OddLength_GivesMiddleLetterToSecondHalf()
	{
		Assert.AreEqual(("pe", "ter"), MemeText.Split("peter"));
	}

	[TestMethod]
	[DataRow(MemeHalf.Left, MemeHalf.Right, "donald")]
	[DataRow(MemeHalf.Left, MemeHalf.Left, "dondon")]
	[DataRow(MemeHalf.Right, MemeHalf.Right, "aldald")]
	[DataRow(MemeHalf.Left, MemeHalf.MirroredLeft, "donnod")]
	[DataRow(MemeHalf.MirroredRight, MemeHalf.Right, "dlaald")]
	[DataRow(MemeHalf.MirroredRight, MemeHalf.MirroredLeft, "dlanod")]
	public void CaptionOf_AnyPanel_JoinsHalvesWithoutSpace(MemeHalf left, MemeHalf right, string expected)
	{
		Assert.AreEqual(expected, MemeText.CaptionOf(new MemePanel(left, right), "donald"));
	}
}
