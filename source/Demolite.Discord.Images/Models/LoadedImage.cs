using ImageMagick;

namespace Demolite.Discord.Images.Models;

public sealed class LoadedImage(MagickImageCollection frames, string format) : IDisposable
{
	public MagickImageCollection Frames { get; } = frames;

	public string Format { get; } = format;

	public bool IsAnimated => Frames.Count > 1;

	/// <summary>
	/// Releases the frames.
	/// </summary>
	public void Dispose() => Frames.Dispose();
}
