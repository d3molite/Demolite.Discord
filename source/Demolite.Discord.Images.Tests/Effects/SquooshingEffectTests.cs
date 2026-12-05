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
	[DataRow(40, 81)]
	[DataRow(20, 41)]
	[DataRow(10, 21)]
	public void Apply_AnyFramesPerStrength_CreatesUnchangedFirstFrameAndFramesPerStrengthTimesStrength(int framesPerStrength, int expectedFrames)
	{
		using var image = Still(400, 300);

		_effect.Apply(image, 25, 2, framesPerStrength);

		Assert.AreEqual(expectedFrames, image.Frames.Count);
	}

	[TestMethod]
	[DataRow(40, 2.5)]
	[DataRow(20, 5.0)]
	[DataRow(10, 10.0)]
	public void Apply_FewerFramesPerStrength_SqueezesMorePerPass(int framesPerStrength, double expectedPercent)
	{
		using var image = Still(400, 300);

		_effect.Apply(image, 50, 2, framesPerStrength);

		_carver.Received(2 * framesPerStrength).Squeeze(Arg.Any<IMagickImage<byte>>(), expectedPercent);
	}

	[TestMethod]
	public void Apply_OnPreviousResult_StartsAgainFromTheUnchangedFirstFrame()
	{
		using var image = Still(1280, 720);
		image.Frames[0].Comment = "original";
		_effect.Apply(image, 25, 1, 40);

		_effect.Apply(image, 25, 1, 10);

		Assert.AreEqual(11, image.Frames.Count);
		Assert.AreEqual("original", image.Frames[0].Comment);
		Assert.AreEqual(640u, image.Frames[0].Width);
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

		_effect.Apply(image, 25, 1, 40);

		Assert.IsTrue(string.IsNullOrEmpty(image.Frames[0].Comment));
		CollectionAssert.AreEqual(
			Enumerable.Range(1, 40).Select(index => index.ToString()).ToArray(),
			image.Frames.Skip(1).Select(frame => frame.Comment).ToArray());
	}

	[TestMethod]
	public void Apply_WideImage_ScalesDownTo640PixelsWide()
	{
		using var image = Still(1280, 720);

		_effect.Apply(image, 25, 1, 40);

		Assert.IsTrue(image.Frames.All(frame => frame.Width == 640 && frame.Height == 360));
	}

	[TestMethod]
	public void Apply_AnyImage_ShowsEachFrameFor50MillisecondsAndPlaysOnce()
	{
		using var image = Still(400, 300);

		_effect.Apply(image, 25, 1, 40);

		Assert.IsTrue(image.Frames.All(frame => frame.AnimationDelay == 5 && frame.AnimationTicksPerSecond == 100));
		var encoded = new ImageEncoder().Encode(image);
		using var decoded = new MagickImageCollection(encoded.Data);
		Assert.AreEqual(1u, decoded[0].AnimationIterations);
	}

	private static LoadedImage Still(uint width, uint height)
		=> new(new MagickImageCollection { new MagickImage(MagickColors.Red, width, height) }, "png");
}
