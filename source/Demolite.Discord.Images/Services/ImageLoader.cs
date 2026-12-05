using Demolite.Core.Models;
using Demolite.Discord.Images.Interfaces;
using Demolite.Discord.Images.Models;
using ImageMagick;

namespace Demolite.Discord.Images.Services;

public sealed class ImageLoader(IImageDownloadRepository repository) : IImageLoader
{
	private const long MaxDownloadBytes = 25L * 1024 * 1024;
	private const int MaxFrames = 300;
	private const uint MaxWidth = 1920;
	private const uint MaxSide = 10000;

	/// <summary>
	/// Downloads the image and reads it only with the decoder of its format.
	/// Images with too many frames or a too long side are rejected before the pixels are read.
	/// Animations become full frames. Images wider than the maximum width are scaled down, keeping the aspect ratio.
	/// </summary>
	public async Task<Result<LoadedImage>> LoadAsync(ImageSource source)
	{
		var download = await repository.DownloadAsync(source.Url, MaxDownloadBytes);

		if (!download.IsSuccess)
			return Result<LoadedImage>.Failure(download.Error!);

		var settings = new MagickReadSettings { Format = ToMagickFormat(source.Format) };

		try
		{
			using var header = Ping(download.Value!, settings);

			if (header.Count > MaxFrames)
				return Result<LoadedImage>.Failure(new Error(ImageErrors.TooManyFrames, "The image has too many frames."));

			if (header.Any(frame => frame.Width > MaxSide || frame.Height > MaxSide))
				return Result<LoadedImage>.Failure(new Error(ImageErrors.Unreadable, "The image is too large to read."));

			return Result<LoadedImage>.Success(new LoadedImage(ReadFrames(download.Value!, settings), source.Format));
		}
		catch (MagickException exception)
		{
			return Result<LoadedImage>.Failure(new Error(ImageErrors.Unreadable, exception.Message, exception));
		}
	}

	/// <summary>
	/// Reads the frame count and sizes without reading the pixels.
	/// </summary>
	private static MagickImageCollection Ping(byte[] data, MagickReadSettings settings)
	{
		var frames = new MagickImageCollection();
		frames.Ping(data, settings);
		return frames;
	}

	/// <summary>
	/// Reads all frames as full images, scaled down to the maximum width.
	/// </summary>
	private static MagickImageCollection ReadFrames(byte[] data, MagickReadSettings settings)
	{
		var frames = new MagickImageCollection(data, settings);

		try
		{
			if (frames.Count > 1)
				frames.Coalesce();

			foreach (var frame in frames.Where(frame => frame.Width > MaxWidth))
				frame.Resize(MaxWidth, 0);

			return frames;
		}
		catch
		{
			frames.Dispose();
			throw;
		}
	}

	private static MagickFormat ToMagickFormat(string format) => format switch
	{
		"jpg" or "jpeg" => MagickFormat.Jpeg,
		"png" => MagickFormat.Png,
		"bmp" => MagickFormat.Bmp,
		"webp" => MagickFormat.WebP,
		"gif" => MagickFormat.Gif,
		_ => throw new ArgumentOutOfRangeException(nameof(format), format, "Unsupported image format.")
	};
}
