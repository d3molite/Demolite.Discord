using Demolite.Core.Models;
using Demolite.Discord.Images.Interfaces;
using Demolite.Discord.Images.Models;
using Demolite.Discord.Images.Services;
using ImageMagick;
using NSubstitute;

namespace Demolite.Discord.Images.Tests.Services;

[TestClass]
public class ImageCommandServiceTests
{
	private const ulong ChannelId = 55;
	private const int UploadLimit = 3;

	private static readonly ImageSource Source = new("https://cdn/image.png", "png");
	private static readonly EncodedImage Encoded = new([1, 2, 3], "png");
	private static readonly EncodedImage TooLarge = new([1, 2, 3, 4], "gif");

	private IImageFinder _finder = null!;
	private IImageLoader _loader = null!;
	private IImageEncoder _encoder = null!;
	private IMirrorEffect _mirror = null!;
	private IReverseEffect _reverse = null!;
	private ISpeedEffect _speed = null!;
	private IJpegEffect _jpeg = null!;
	private IMandalaEffect _mandala = null!;
	private IMemeEffect _meme = null!;
	private ISquooshEffect _squoosh = null!;
	private ISquooshingEffect _squooshing = null!;
	private ImageCommandService _service = null!;

	[TestInitialize]
	public void Initialize()
	{
		_finder = Substitute.For<IImageFinder>();
		_loader = Substitute.For<IImageLoader>();
		_encoder = Substitute.For<IImageEncoder>();
		_mirror = Substitute.For<IMirrorEffect>();
		_reverse = Substitute.For<IReverseEffect>();
		_speed = Substitute.For<ISpeedEffect>();
		_jpeg = Substitute.For<IJpegEffect>();
		_mandala = Substitute.For<IMandalaEffect>();
		_meme = Substitute.For<IMemeEffect>();
		_squoosh = Substitute.For<ISquooshEffect>();
		_squooshing = Substitute.For<ISquooshingEffect>();

		_finder.FindAsync(ChannelId).Returns(Result<ImageSource>.Success(Source));
		LoadsStill();
		_encoder.Encode(Arg.Any<LoadedImage>()).Returns(Encoded);
		_encoder.Encode(Arg.Any<LoadedImage>(), Arg.Any<StillFormat>()).Returns(Encoded);

		var effects = new ImageEffects(_mirror, _reverse, _speed, _jpeg, _mandala, _meme, _squoosh, _squooshing);
		_service = new ImageCommandService(_finder, _loader, _encoder, effects);
	}

	[TestMethod]
	[DataRow(ImageCommandKind.Waaw, MirrorDirection.LeftToRight)]
	[DataRow(ImageCommandKind.Woow, MirrorDirection.RightToLeft)]
	[DataRow(ImageCommandKind.Haah, MirrorDirection.TopToBottom)]
	[DataRow(ImageCommandKind.Hooh, MirrorDirection.BottomToTop)]
	public async Task RunAsync_MirrorCommand_MirrorsInItsDirection(ImageCommandKind kind, MirrorDirection direction)
	{
		var result = await _service.RunAsync(new ImageCommand(kind), ChannelId, UploadLimit);

		_mirror.Received(1).Apply(Arg.Any<LoadedImage>(), direction);
		Assert.AreSame(Encoded, result.Value);
	}

	[TestMethod]
	public async Task RunAsync_ReverseOnAnimation_ReversesImage()
	{
		LoadsAnimation();

		await _service.RunAsync(new ImageCommand(ImageCommandKind.Reverse), ChannelId, UploadLimit);

		_reverse.Received(1).Apply(Arg.Any<LoadedImage>());
	}

	[TestMethod]
	public async Task RunAsync_GifSpeedOnAnimation_ChangesSpeedByFactor()
	{
		LoadsAnimation();

		await _service.RunAsync(new ImageCommand(ImageCommandKind.GifSpeed) { Factor = 2.5 }, ChannelId, UploadLimit);

		_speed.Received(1).Apply(Arg.Any<LoadedImage>(), 2.5);
	}

	[TestMethod]
	[DataRow(ImageCommandKind.Reverse)]
	[DataRow(ImageCommandKind.GifSpeed)]
	public async Task RunAsync_AnimatedOnlyCommandOnStillImage_ReturnsNotAnimated(ImageCommandKind kind)
	{
		var result = await _service.RunAsync(new ImageCommand(kind), ChannelId, UploadLimit);

		Assert.AreEqual(ImageErrors.NotAnimated, result.Error!.Code);
		_reverse.DidNotReceiveWithAnyArgs().Apply(null!);
		_speed.DidNotReceiveWithAnyArgs().Apply(null!, default);
	}

	[TestMethod]
	public async Task RunAsync_NeedsMoreJpeg_EncodesStillImagesAsJpg()
	{
		await _service.RunAsync(new ImageCommand(ImageCommandKind.NeedsMoreJpeg), ChannelId, UploadLimit);

		_jpeg.Received(1).Apply(Arg.Any<LoadedImage>());
		_encoder.Received(1).Encode(Arg.Any<LoadedImage>(), StillFormat.Jpg);
	}

	[TestMethod]
	public async Task RunAsync_Mandala_UsesSlice()
	{
		await _service.RunAsync(new ImageCommand(ImageCommandKind.Mandala) { Slice = 6 }, ChannelId, UploadLimit);

		_mandala.Received(1).Apply(Arg.Any<LoadedImage>(), 6);
	}

	[TestMethod]
	public async Task RunAsync_Memeify_UsesTextAndGridAndEncodesStillImagesAsPng()
	{
		await _service.RunAsync(new ImageCommand(ImageCommandKind.Memeify) { Text = "donald", Grid = 4 }, ChannelId, UploadLimit);

		_meme.Received(1).Apply(Arg.Any<LoadedImage>(), "donald", 4);
		_encoder.Received(1).Encode(Arg.Any<LoadedImage>(), StillFormat.Png);
	}

	[TestMethod]
	public async Task RunAsync_Squoosh_UsesScaleAndStrength()
	{
		await _service.RunAsync(new ImageCommand(ImageCommandKind.Squoosh) { Scale = 60, Strength = 4 }, ChannelId, UploadLimit);

		_squoosh.Received(1).Apply(Arg.Any<LoadedImage>(), 60, 4);
	}

	[TestMethod]
	public async Task RunAsync_SquooshingOnStillImage_UsesScaleAndStrength()
	{
		await _service.RunAsync(new ImageCommand(ImageCommandKind.Squooshing) { Scale = 60, Strength = 4 }, ChannelId, UploadLimit);

		_squooshing.Received(1).Apply(Arg.Any<LoadedImage>(), 60, 4, 40);
	}

	[TestMethod]
	public async Task RunAsync_SquooshingLargerThanUploadLimit_RetriesWithFewerFrames()
	{
		_encoder.Encode(Arg.Any<LoadedImage>()).Returns(TooLarge, TooLarge, Encoded);

		var result = await _service.RunAsync(new ImageCommand(ImageCommandKind.Squooshing) { Scale = 60, Strength = 4 }, ChannelId, UploadLimit);

		Assert.AreSame(Encoded, result.Value);
		Received.InOrder(() =>
		{
			_squooshing.Apply(Arg.Any<LoadedImage>(), 60, 4, 40);
			_squooshing.Apply(Arg.Any<LoadedImage>(), 60, 4, 20);
			_squooshing.Apply(Arg.Any<LoadedImage>(), 60, 4, 10);
		});
	}

	[TestMethod]
	public async Task RunAsync_SquooshingStillTooLargeWithTenFramesPerStrength_ReturnsResultTooLarge()
	{
		_encoder.Encode(Arg.Any<LoadedImage>()).Returns(TooLarge);

		var result = await _service.RunAsync(new ImageCommand(ImageCommandKind.Squooshing), ChannelId, UploadLimit);

		Assert.AreEqual(ImageErrors.ResultTooLarge, result.Error!.Code);
		_squooshing.ReceivedWithAnyArgs(3).Apply(null!, default, default, default);
	}

	[TestMethod]
	public async Task RunAsync_OtherCommandLargerThanUploadLimit_ReturnsResultUnchecked()
	{
		_encoder.Encode(Arg.Any<LoadedImage>()).Returns(TooLarge);

		var result = await _service.RunAsync(new ImageCommand(ImageCommandKind.Waaw), ChannelId, UploadLimit);

		Assert.AreSame(TooLarge, result.Value);
	}

	[TestMethod]
	public async Task RunAsync_SquooshingOnAnimation_ReturnsNotStill()
	{
		LoadsAnimation();

		var result = await _service.RunAsync(new ImageCommand(ImageCommandKind.Squooshing), ChannelId, UploadLimit);

		Assert.AreEqual(ImageErrors.NotStill, result.Error!.Code);
		_squooshing.DidNotReceiveWithAnyArgs().Apply(null!, default, default, default);
	}

	[TestMethod]
	[DataRow(ImageCommandKind.Squoosh, 0, 2)]
	[DataRow(ImageCommandKind.Squoosh, 101, 2)]
	[DataRow(ImageCommandKind.Squoosh, 25, 0)]
	[DataRow(ImageCommandKind.Squoosh, 25, 11)]
	[DataRow(ImageCommandKind.Squooshing, 0, 2)]
	[DataRow(ImageCommandKind.Squooshing, 25, 11)]
	public async Task RunAsync_ScaleOrStrengthOutsideRange_ReturnsInvalidOption(ImageCommandKind kind, int scale, int strength)
	{
		var result = await _service.RunAsync(new ImageCommand(kind) { Scale = scale, Strength = strength }, ChannelId, UploadLimit);

		Assert.AreEqual(ImageErrors.InvalidOption, result.Error!.Code);
	}

	[TestMethod]
	[DataRow(0.09)]
	[DataRow(10.01)]
	public async Task RunAsync_FactorOutsideRange_ReturnsInvalidOptionWithoutSearching(double factor)
	{
		var result = await _service.RunAsync(new ImageCommand(ImageCommandKind.GifSpeed) { Factor = factor }, ChannelId, UploadLimit);

		Assert.AreEqual(ImageErrors.InvalidOption, result.Error!.Code);
		await _finder.DidNotReceiveWithAnyArgs().FindAsync(default);
	}

	[TestMethod]
	[DataRow(0)]
	[DataRow(9)]
	public async Task RunAsync_SliceOutsideRange_ReturnsInvalidOption(int slice)
	{
		var result = await _service.RunAsync(new ImageCommand(ImageCommandKind.Mandala) { Slice = slice }, ChannelId, UploadLimit);

		Assert.AreEqual(ImageErrors.InvalidOption, result.Error!.Code);
	}

	[TestMethod]
	[DataRow(1)]
	[DataRow(5)]
	public async Task RunAsync_GridOutsideRange_ReturnsInvalidOption(int grid)
	{
		var result = await _service.RunAsync(new ImageCommand(ImageCommandKind.Memeify) { Text = "donald", Grid = grid }, ChannelId, UploadLimit);

		Assert.AreEqual(ImageErrors.InvalidOption, result.Error!.Code);
	}

	[TestMethod]
	[DataRow("")]
	[DataRow("   ")]
	[DataRow("abcdefghijklmnopqrstu")]
	public async Task RunAsync_TextEmptyOrLongerThan20_ReturnsInvalidOption(string text)
	{
		var result = await _service.RunAsync(new ImageCommand(ImageCommandKind.Memeify) { Text = text }, ChannelId, UploadLimit);

		Assert.AreEqual(ImageErrors.InvalidOption, result.Error!.Code);
	}

	[TestMethod]
	public async Task RunAsync_NoImageFound_ReturnsFinderError()
	{
		_finder.FindAsync(ChannelId).Returns(Result<ImageSource>.Failure(new Error(ImageErrors.NotFound, "No image")));

		var result = await _service.RunAsync(new ImageCommand(ImageCommandKind.Waaw), ChannelId, UploadLimit);

		Assert.AreEqual(ImageErrors.NotFound, result.Error!.Code);
	}

	[TestMethod]
	public async Task RunAsync_ImageCannotBeLoaded_ReturnsLoaderError()
	{
		_loader.LoadAsync(Source).Returns(Result<LoadedImage>.Failure(new Error(ImageErrors.TooManyFrames, "Too many")));

		var result = await _service.RunAsync(new ImageCommand(ImageCommandKind.Waaw), ChannelId, UploadLimit);

		Assert.AreEqual(ImageErrors.TooManyFrames, result.Error!.Code);
		_mirror.DidNotReceiveWithAnyArgs().Apply(null!, default);
	}

	private void LoadsStill()
		=> _loader.LoadAsync(Source).Returns(_ => Result<LoadedImage>.Success(
			new LoadedImage(new MagickImageCollection { new MagickImage(MagickColors.Red, 2, 2) }, "png")));

	private void LoadsAnimation()
		=> _loader.LoadAsync(Source).Returns(_ => Result<LoadedImage>.Success(
			new LoadedImage(new MagickImageCollection
			{
				new MagickImage(MagickColors.Red, 2, 2),
				new MagickImage(MagickColors.Blue, 2, 2)
			}, "gif")));
}
