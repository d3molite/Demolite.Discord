using Demolite.Discord.Images.Effects;
using Demolite.Discord.Images.Interfaces;
using Demolite.Discord.Images.Models;
using ImageMagick;
using NSubstitute;

namespace Demolite.Discord.Images.Tests.Effects;

[TestClass]
public class SquooshEffectTests
{
	private ISeamCarver _carver = null!;
	private SquooshEffect _effect = null!;

	[TestInitialize]
	public void Initialize()
	{
		_carver = Substitute.For<ISeamCarver>();
		_effect = new SquooshEffect(_carver);
	}

	[TestMethod]
	public void Apply_StillImage_RunsStrengthPassesOfHalfTheScale()
	{
		using var image = new LoadedImage(new MagickImageCollection { new MagickImage(MagickColors.Red, 4, 4) }, "png");

		_effect.Apply(image, 25, 3);

		_carver.Received(3).Squeeze(image.Frames[0], 12.5);
	}

	[TestMethod]
	public void Apply_Animation_RunsTwoPassesPerFrameIgnoringStrength()
	{
		using var image = TestAnimations.Create([10, 10, 10]);

		_effect.Apply(image, 100, 7);

		foreach (var frame in image.Frames)
			_carver.Received(2).Squeeze(frame, 50);
	}
}
