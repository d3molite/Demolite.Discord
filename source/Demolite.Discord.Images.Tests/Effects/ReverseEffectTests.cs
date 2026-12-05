using Demolite.Discord.Images.Effects;

namespace Demolite.Discord.Images.Tests.Effects;

[TestClass]
public class ReverseEffectTests
{
	private readonly ReverseEffect _effect = new();

	[TestMethod]
	public void Apply_ThreeFrames_ReversesOrder()
	{
		using var image = TestAnimations.Create([10, 10, 10]);

		_effect.Apply(image);

		CollectionAssert.AreEqual(new[] { 2, 1, 0 }, TestAnimations.MarkersOf(image));
	}

	[TestMethod]
	public void Apply_DifferentDelays_EachFrameKeepsItsDelay()
	{
		using var image = TestAnimations.Create([10, 20, 30]);

		_effect.Apply(image);

		CollectionAssert.AreEqual(new uint[] { 30, 20, 10 }, image.Frames.Select(frame => frame.AnimationDelay).ToArray());
	}
}
