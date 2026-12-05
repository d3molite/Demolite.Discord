using ImageMagick;

namespace Demolite.Discord.Images.Interfaces;

public interface ISeamCarver
{
	/// <summary>
	/// Removes the percentage of the frame's width and height with content aware scaling, then stretches it back to its size.
	/// </summary>
	public void Squeeze(IMagickImage<byte> frame, double percent);
}
