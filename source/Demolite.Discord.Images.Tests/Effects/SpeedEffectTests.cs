using Demolite.Discord.Images.Effects;
using Demolite.Discord.Images.Models;

namespace Demolite.Discord.Images.Tests.Effects;

[TestClass]
public class SpeedEffectTests
{
	private readonly SpeedEffect _effect = new();

	[TestMethod]
	public void Apply_FactorTwo_HalvesDisplayTimes()
	{
		using var image = TestAnimations.Create([10, 20, 30]);

		_effect.Apply(image, 2);

		CollectionAssert.AreEqual(new uint[] { 5, 10, 15 }, DelaysOf(image));
	}

	[TestMethod]
	public void Apply_FactorHalf_DoublesDisplayTimes()
	{
		using var image = TestAnimations.Create([10, 20]);

		_effect.Apply(image, 0.5);

		CollectionAssert.AreEqual(new uint[] { 20, 40 }, DelaysOf(image));
	}

	[TestMethod]
	public void Apply_AnyFactor_KeepsAllFramesWhenFastEnough()
	{
		using var image = TestAnimations.Create([10, 10, 10]);

		_effect.Apply(image, 5);

		CollectionAssert.AreEqual(new[] { 0, 1, 2 }, TestAnimations.MarkersOf(image));
	}

	[TestMethod]
	public void Apply_DisplayTimeWouldDropBelow20Ms_LeavesOutFramesAndKeepsSpeed()
	{
		using var image = TestAnimations.Create([4, 4, 4, 4, 4, 4, 4, 4, 4, 4]);

		_effect.Apply(image, 4);

		CollectionAssert.AreEqual(new[] { 0, 2, 4, 6, 8 }, TestAnimations.MarkersOf(image));
		CollectionAssert.AreEqual(new uint[] { 2, 2, 2, 2, 2 }, DelaysOf(image));
	}

	[TestMethod]
	public void Apply_ShortLastGroup_AddsItsTimeToThePreviousFrame()
	{
		using var image = TestAnimations.Create([4, 4, 4, 4, 4]);

		_effect.Apply(image, 4);

		CollectionAssert.AreEqual(new[] { 0, 2 }, TestAnimations.MarkersOf(image));
		CollectionAssert.AreEqual(new uint[] { 2, 3 }, DelaysOf(image));
	}

	[TestMethod]
	[DataRow(0u)]
	[DataRow(1u)]
	public void Apply_DisplayTimeBelow20Ms_CountsAs100Ms(uint delay)
	{
		using var image = TestAnimations.Create([delay, delay]);

		_effect.Apply(image, 2);

		CollectionAssert.AreEqual(new uint[] { 5, 5 }, DelaysOf(image));
	}

	private static uint[] DelaysOf(LoadedImage image)
		=> image.Frames.Select(frame => frame.AnimationDelay).ToArray();
}
