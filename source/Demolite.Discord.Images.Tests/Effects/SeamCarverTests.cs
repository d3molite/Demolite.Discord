using Demolite.Discord.Images.Effects;
using ImageMagick;

namespace Demolite.Discord.Images.Tests.Effects;

[TestClass]
public class SeamCarverTests
{
	private readonly SeamCarver _carver = new();

	[TestMethod]
	public void Squeeze_AnyPercent_KeepsSize()
	{
		using var frame = new MagickImage("logo:");
		var (width, height) = (frame.Width, frame.Height);

		_carver.Squeeze(frame, 25);

		Assert.AreEqual(width, frame.Width);
		Assert.AreEqual(height, frame.Height);
	}

	[TestMethod]
	public void Squeeze_DetailedImage_ChangesPixels()
	{
		using var original = new MagickImage("logo:");
		using var frame = original.Clone();

		_carver.Squeeze(frame, 25);

		Assert.IsTrue(original.Compare(frame, ErrorMetric.RootMeanSquared) > 0.01);
	}
}
