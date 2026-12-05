using Demolite.Discord.Images.Effects;
using Demolite.Discord.Images.Interfaces;
using Demolite.Discord.Images.Models;
using ImageMagick;
using NSubstitute;

namespace Demolite.Discord.Images.Tests.Effects;

[TestClass]
public class SquooshingEffectTests
{
	private ISeamCarver _carver = null!;
	private SquooshingEffect _effect = null!;

	[TestInitialize]
	public void Initialize()
	{
		_carver = Substitute.For<ISeamCarver>();
		_effect = new SquooshingEffect(_carver);
	}

	[TestMethod]
	public void Apply_AnyStrength_CreatesUnchangedFirstFrameAndTenFramesPerStrength()
	{
		using var image = Still(400, 300);

		_effect.Apply(image, 25, 2);

		Assert.AreEqual(21, image.Frames.Count);
	}

	[TestMethod]
	public void Apply_AnyScale_RunsOnePassOfOneTwentiethOfTheScalePerFrame()
	{
		using var image = Still(400, 300);

		_effect.Apply(image, 50, 2);

		_carver.Received(20).Squeeze(Arg.Any<IMagickImage<byte>>(), 2.5);
	}

	[TestMethod]
	public void Apply_AnyImage_EachFrameBuildsOnThePreviousFrame()
	{
		var squeezed = new List<IMagickImage<byte>>();
		_carver.When(carver => carver.Squeeze(Arg.Any<IMagickImage<byte>>(), Arg.Any<double>()))
			.Do(call =>
			{
				var frame = call.Arg<IMagickImage<byte>>();
				squeezed.Add(frame);
				frame.Comment = (squeezed.Count).ToString();
			});
		using var image = Still(400, 300);

		_effect.Apply(image, 25, 1);

		Assert.IsTrue(string.IsNullOrEmpty(image.Frames[0].Comment));
		CollectionAssert.AreEqual(
			Enumerable.Range(1, 10).Select(index => index.ToString()).ToArray(),
			image.Frames.Skip(1).Select(frame => frame.Comment).ToArray());
	}

	[TestMethod]
	public void Apply_WideImage_ScalesDownTo640PixelsWide()
	{
		using var image = Still(1280, 720);

		_effect.Apply(image, 25, 1);

		Assert.IsTrue(image.Frames.All(frame => frame.Width == 640 && frame.Height == 360));
	}

	[TestMethod]
	public void Apply_AnyImage_ShowsEachFrameFor50MillisecondsAndPlaysOnce()
	{
		using var image = Still(400, 300);

		_effect.Apply(image, 25, 1);

		Assert.IsTrue(image.Frames.All(frame => frame.AnimationDelay == 5 && frame.AnimationTicksPerSecond == 100));
		var encoded = new ImageEncoder().Encode(image);
		using var decoded = new MagickImageCollection(encoded.Data);
		Assert.AreEqual(1u, decoded[0].AnimationIterations);
	}

	private static LoadedImage Still(uint width, uint height)
		=> new(new MagickImageCollection { new MagickImage(MagickColors.Red, width, height) }, "png");
}
