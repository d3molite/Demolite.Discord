using Demolite.Core.Models;
using Demolite.Discord.Images.Interfaces;
using Demolite.Discord.Images.Models;

namespace Demolite.Discord.Images.Services;

public sealed class ImageCommandService(
	IImageFinder finder,
	IImageLoader loader,
	IImageEncoder encoder,
	ImageEffects effects) : IImageCommandService
{
	private const double MinFactor = 0.1;
	private const double MaxFactor = 10;
	private const int MinSlice = 1;
	private const int MaxSlice = 8;
	private const int MinGrid = 2;
	private const int MaxGrid = 4;
	private const int MaxTextLength = 20;
	private const int MinScale = 1;
	private const int MaxScale = 100;
	private const int MinStrength = 1;
	private const int MaxStrength = 10;

	private static readonly int[] SquooshingFramesPerStrength = [40, 20, 10];

	/// <summary>
	/// Checks the options, finds and loads the newest image in the channel, applies the command's effect and encodes the result.
	/// </summary>
	public async Task<Result<EncodedImage>> RunAsync(ImageCommand command, ulong channelId, long uploadLimit)
	{
		if (!HasValidOptions(command))
			return Failure(ImageErrors.InvalidOption, "An option is outside its allowed range.");

		var source = await finder.FindAsync(channelId);
		if (!source.IsSuccess)
			return Result<EncodedImage>.Failure(source.Error!);

		var loaded = await loader.LoadAsync(source.Value!);
		if (!loaded.IsSuccess)
			return Result<EncodedImage>.Failure(loaded.Error!);

		using var image = loaded.Value!;

		if (NeedsAnimation(command.Kind) && !image.IsAnimated)
			return Failure(ImageErrors.NotAnimated, "The command needs an animated image.");

		if (NeedsStillImage(command.Kind) && image.IsAnimated)
			return Failure(ImageErrors.NotStill, "The command needs a still image.");

		if (command.Kind == ImageCommandKind.Squooshing)
			return SquooshWithinLimit(command, image, uploadLimit);

		return Result<EncodedImage>.Success(ApplyAndEncode(command, image));
	}

	/// <summary>
	/// Builds the squooshing animation with fewer frames per strength until the encoded GIF fits the upload limit.
	/// </summary>
	private Result<EncodedImage> SquooshWithinLimit(ImageCommand command, LoadedImage image, long uploadLimit)
	{
		foreach (var framesPerStrength in SquooshingFramesPerStrength)
		{
			effects.Squooshing.Apply(image, command.Scale, command.Strength, framesPerStrength);
			var encoded = encoder.Encode(image);

			if (encoded.Data.Length <= uploadLimit)
				return Result<EncodedImage>.Success(encoded);
		}

		return Failure(ImageErrors.ResultTooLarge, "The squooshing animation is larger than the upload limit.");
	}

	private static bool HasValidOptions(ImageCommand command) => command.Kind switch
	{
		ImageCommandKind.GifSpeed => command.Factor is >= MinFactor and <= MaxFactor,
		ImageCommandKind.Mandala => command.Slice is >= MinSlice and <= MaxSlice,
		ImageCommandKind.Memeify => command.Grid is >= MinGrid and <= MaxGrid
			&& command.Text.Trim().Length is > 0 and <= MaxTextLength,
		ImageCommandKind.Squoosh or ImageCommandKind.Squooshing => command.Scale is >= MinScale and <= MaxScale
			&& command.Strength is >= MinStrength and <= MaxStrength,
		_ => true
	};

	private static bool NeedsAnimation(ImageCommandKind kind) => kind is ImageCommandKind.Reverse or ImageCommandKind.GifSpeed;

	private static bool NeedsStillImage(ImageCommandKind kind) => kind is ImageCommandKind.Squooshing;

	/// <summary>
	/// Applies the effect of the command and encodes the image in the output format of the command.
	/// </summary>
	private EncodedImage ApplyAndEncode(ImageCommand command, LoadedImage image)
	{
		switch (command.Kind)
		{
			case ImageCommandKind.Waaw:
				effects.Mirror.Apply(image, MirrorDirection.LeftToRight);
				break;
			case ImageCommandKind.Woow:
				effects.Mirror.Apply(image, MirrorDirection.RightToLeft);
				break;
			case ImageCommandKind.Haah:
				effects.Mirror.Apply(image, MirrorDirection.TopToBottom);
				break;
			case ImageCommandKind.Hooh:
				effects.Mirror.Apply(image, MirrorDirection.BottomToTop);
				break;
			case ImageCommandKind.Reverse:
				effects.Reverse.Apply(image);
				break;
			case ImageCommandKind.GifSpeed:
				effects.Speed.Apply(image, command.Factor);
				break;
			case ImageCommandKind.NeedsMoreJpeg:
				effects.Jpeg.Apply(image);
				return encoder.Encode(image, StillFormat.Jpg);
			case ImageCommandKind.Mandala:
				effects.Mandala.Apply(image, command.Slice);
				break;
			case ImageCommandKind.Memeify:
				effects.Meme.Apply(image, command.Text.Trim(), command.Grid);
				return encoder.Encode(image, StillFormat.Png);
			case ImageCommandKind.Squoosh:
				effects.Squoosh.Apply(image, command.Scale, command.Strength);
				break;
		}

		return encoder.Encode(image);
	}

	private static Result<EncodedImage> Failure(string code, string message)
		=> Result<EncodedImage>.Failure(new Error(code, message));
}
