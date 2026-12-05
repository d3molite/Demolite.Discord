using Demolite.Core.Models;

namespace Demolite.Discord.Images.Interfaces;

public interface IImageDownloadRepository
{
	/// <summary>
	/// Downloads the file at the URL. Fails when it is larger than the maximum number of bytes.
	/// </summary>
	public Task<Result<byte[]>> DownloadAsync(string url, long maxBytes);
}
