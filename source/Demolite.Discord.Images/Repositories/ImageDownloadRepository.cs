using Demolite.Core.Models;
using Demolite.Discord.Images.Interfaces;
using Demolite.Discord.Images.Models;

namespace Demolite.Discord.Images.Repositories;

public sealed class ImageDownloadRepository(IHttpClientFactory httpClientFactory) : IImageDownloadRepository
{
	private const int BufferSize = 81920;

	/// <summary>
	/// Downloads the file at the URL. Stops as soon as the reported or read size exceeds the maximum number of bytes.
	/// </summary>
	public async Task<Result<byte[]>> DownloadAsync(string url, long maxBytes)
	{
		try
		{
			using var httpClient = httpClientFactory.CreateClient();
			using var response = await httpClient.GetAsync(url, HttpCompletionOption.ResponseHeadersRead);

			if (!response.IsSuccessStatusCode)
				return DownloadFailed($"The server answered {(int)response.StatusCode}.");

			if (response.Content.Headers.ContentLength > maxBytes)
				return TooLarge();

			await using var stream = await response.Content.ReadAsStreamAsync();
			return await ReadLimitedAsync(stream, maxBytes);
		}
		catch (HttpRequestException exception)
		{
			return DownloadFailed(exception.Message);
		}
		catch (TaskCanceledException exception)
		{
			return DownloadFailed(exception.Message);
		}
	}

	/// <summary>
	/// Reads the stream to the end, or fails as soon as more than the maximum number of bytes were read.
	/// </summary>
	private static async Task<Result<byte[]>> ReadLimitedAsync(Stream stream, long maxBytes)
	{
		using var data = new MemoryStream();
		var buffer = new byte[BufferSize];
		int read;

		while ((read = await stream.ReadAsync(buffer)) > 0)
		{
			if (data.Length + read > maxBytes)
				return TooLarge();

			data.Write(buffer, 0, read);
		}

		return Result<byte[]>.Success(data.ToArray());
	}

	private static Result<byte[]> TooLarge()
		=> Result<byte[]>.Failure(new Error(ImageErrors.TooLarge, "The image is too large."));

	private static Result<byte[]> DownloadFailed(string message)
		=> Result<byte[]>.Failure(new Error(ImageErrors.DownloadFailed, message));
}
