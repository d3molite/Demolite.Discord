using System.Text;
using Demolite.Core.Models;
using Demolite.Discord.Images.Interfaces;
using Demolite.Discord.Images.Models;
using Demolite.Discord.Images.Services;
using ImageMagick;
using NSubstitute;

namespace Demolite.Discord.Images.Tests.Services;

[TestClass]
public class ImageLoaderTests
{
	private const string Url = "https://cdn/image";
	private const long MaxDownloadBytes = 25L * 1024 * 1024;

	private IImageDownloadRepository _repository = null!;
	private ImageLoader _loader = null!;

	[TestInitialize]
	public void Initialize()
	{
		_repository = Substitute.For<IImageDownloadRepository>();
		_loader = new ImageLoader(_repository);
	}

	[TestMethod]
	public async Task LoadAsync_AnyImage_DownloadsAtMost25Megabytes()
	{
		Downloads(TestImages.Still(10, 10, MagickFormat.Png));

		using var result = await LoadAsync("png");

		await _repository.Received(1).DownloadAsync(Url, MaxDownloadBytes);
	}

	[TestMethod]
	public async Task LoadAsync_DownloadFails_ReturnsDownloadError()
	{
		_repository.DownloadAsync(default!, default)
			.ReturnsForAnyArgs(Result<byte[]>.Failure(new Error(ImageErrors.TooLarge, "Too large")));

		using var result = await LoadAsync("png");

		Assert.AreEqual(ImageErrors.TooLarge, result.Error!.Code);
	}

	[TestMethod]
	public async Task LoadAsync_StillPng_ReturnsOneFrameNotAnimated()
	{
		Downloads(TestImages.Still(10, 10, MagickFormat.Png));

		using var result = await LoadAsync("png");

		Assert.AreEqual(1, result.Value!.Frames.Count);
		Assert.IsFalse(result.Value.IsAnimated);
	}

	[TestMethod]
	public async Task LoadAsync_AnyImage_KeepsFormatOfSource()
	{
		Downloads(TestImages.Still(10, 10, MagickFormat.Jpeg));

		using var result = await LoadAsync("jpg");

		Assert.AreEqual("jpg", result.Value!.Format);
	}

	[TestMethod]
	public async Task LoadAsync_GifWithThreeFrames_ReturnsAnimatedWithThreeFrames()
	{
		Downloads(TestImages.Animated(3, 10, 10, MagickFormat.Gif));

		using var result = await LoadAsync("gif");

		Assert.AreEqual(3, result.Value!.Frames.Count);
		Assert.IsTrue(result.Value.IsAnimated);
	}

	[TestMethod]
	public async Task LoadAsync_AnimatedWebp_ReturnsAnimated()
	{
		Downloads(TestImages.Animated(2, 10, 10, MagickFormat.WebP));

		using var result = await LoadAsync("webp");

		Assert.IsTrue(result.Value!.IsAnimated);
	}

	[TestMethod]
	public async Task LoadAsync_GifWith300Frames_ReturnsImage()
	{
		Downloads(TestImages.Animated(300, 2, 2, MagickFormat.Gif));

		using var result = await LoadAsync("gif");

		Assert.AreEqual(300, result.Value!.Frames.Count);
	}

	[TestMethod]
	public async Task LoadAsync_GifWith301Frames_ReturnsTooManyFrames()
	{
		Downloads(TestImages.Animated(301, 2, 2, MagickFormat.Gif));

		using var result = await LoadAsync("gif");

		Assert.AreEqual(ImageErrors.TooManyFrames, result.Error!.Code);
	}

	[TestMethod]
	public async Task LoadAsync_WiderThan1920_ScalesTo1920KeepingAspectRatio()
	{
		Downloads(TestImages.Still(3840, 1000, MagickFormat.Png));

		using var result = await LoadAsync("png");

		var frame = result.Value!.Frames[0];
		Assert.AreEqual(1920u, frame.Width);
		Assert.AreEqual(500u, frame.Height);
	}

	[TestMethod]
	public async Task LoadAsync_AnimationWiderThan1920_ScalesEveryFrame()
	{
		Downloads(TestImages.Animated(2, 3840, 100, MagickFormat.Gif));

		using var result = await LoadAsync("gif");

		Assert.IsTrue(result.Value!.Frames.All(frame => frame.Width == 1920));
	}

	[TestMethod]
	public async Task LoadAsync_NarrowerThan1920_KeepsSize()
	{
		Downloads(TestImages.Still(1000, 400, MagickFormat.Png));

		using var result = await LoadAsync("png");

		Assert.AreEqual(1000u, result.Value!.Frames[0].Width);
	}

	[TestMethod]
	public async Task LoadAsync_SideLongerThan10000_ReturnsUnreadable()
	{
		Downloads(TestImages.Still(10001, 1, MagickFormat.Png));

		using var result = await LoadAsync("png");

		Assert.AreEqual(ImageErrors.Unreadable, result.Error!.Code);
	}

	[TestMethod]
	public async Task LoadAsync_SideOf10000_ReturnsImage()
	{
		Downloads(TestImages.Still(1, 10000, MagickFormat.Png));

		using var result = await LoadAsync("png");

		Assert.IsNotNull(result.Value);
	}

	[TestMethod]
	public async Task LoadAsync_DataIsNoImage_ReturnsUnreadable()
	{
		Downloads(Encoding.UTF8.GetBytes("not an image"));

		using var result = await LoadAsync("png");

		Assert.AreEqual(ImageErrors.Unreadable, result.Error!.Code);
	}

	[TestMethod]
	public async Task LoadAsync_DataDoesNotMatchExtension_ReturnsUnreadable()
	{
		Downloads(TestImages.Still(10, 10, MagickFormat.Png));

		using var result = await LoadAsync("gif");

		Assert.AreEqual(ImageErrors.Unreadable, result.Error!.Code);
	}

	private void Downloads(byte[] data)
		=> _repository.DownloadAsync(default!, default).ReturnsForAnyArgs(Result<byte[]>.Success(data));

	private async Task<DisposableResult> LoadAsync(string format)
		=> new(await _loader.LoadAsync(new ImageSource(Url, format)));

	/// <summary>
	/// Wraps the result so a loaded image is disposed after the test.
	/// </summary>
	private sealed class DisposableResult(Result<LoadedImage> result) : IDisposable
	{
		public LoadedImage? Value => result.Value;

		public Error? Error => result.Error;

		public void Dispose() => result.Value?.Dispose();
	}
}
