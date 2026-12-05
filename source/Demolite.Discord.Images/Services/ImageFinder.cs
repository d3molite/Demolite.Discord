using Demolite.Core.Models;
using Demolite.Discord.Images.Interfaces;
using Demolite.Discord.Images.Models;
using NetCord.Rest;

namespace Demolite.Discord.Images.Services;

public sealed class ImageFinder(IChannelMessageRepository repository) : IImageFinder
{
	private const int SearchedMessages = 10;

	private static readonly HashSet<string> SupportedFormats = ["jpg", "jpeg", "png", "bmp", "webp", "gif"];

	/// <summary>
	/// Finds the newest supported image in the last ten messages of the channel.
	/// Attachments are checked before embed images.
	/// </summary>
	public async Task<Result<ImageSource>> FindAsync(ulong channelId)
	{
		var messages = await repository.GetLatestMessagesAsync(channelId, SearchedMessages);

		if (!messages.IsSuccess)
			return Result<ImageSource>.Failure(messages.Error!);

		var image = messages.Value!.SelectMany(ImagesOf).FirstOrDefault();

		return image is null
			? Result<ImageSource>.Failure(new Error(IImageFinder.NotFoundCode, "No image found."))
			: Result<ImageSource>.Success(image);
	}

	/// <summary>
	/// Returns the supported images of the message, attachments first, then embed images and thumbnails.
	/// </summary>
	private static IEnumerable<ImageSource> ImagesOf(RestMessage message)
	{
		var attachments = message.Attachments
			.Select(attachment => ToImageSource(attachment.Url, attachment.FileName));

		var embeds = message.Embeds
			.SelectMany(embed => new[] { embed.Image?.Url, embed.Thumbnail?.Url })
			.OfType<string>()
			.Select(url => ToImageSource(url, PathOf(url)));

		return attachments.Concat(embeds).OfType<ImageSource>();
	}

	/// <summary>
	/// Returns the path of the URL without query, or an empty text when the URL is invalid.
	/// </summary>
	private static string PathOf(string url)
		=> Uri.TryCreate(url, UriKind.Absolute, out var uri) ? uri.AbsolutePath : string.Empty;

	/// <summary>
	/// Creates the image source when the file name has a supported extension, otherwise returns no value.
	/// </summary>
	private static ImageSource? ToImageSource(string url, string fileName)
	{
		var format = Path.GetExtension(fileName).TrimStart('.').ToLowerInvariant();
		return SupportedFormats.Contains(format) ? new ImageSource(url, format) : null;
	}
}
