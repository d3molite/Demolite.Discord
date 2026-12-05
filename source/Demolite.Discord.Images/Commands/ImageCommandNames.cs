using Demolite.Discord.Images.Models;

namespace Demolite.Discord.Images.Commands;

public static class ImageCommandNames
{
	public const string Factor = "factor";
	public const string Slice = "slice";
	public const string Text = "text";
	public const string Grid = "grid";
	public const string GridGerman = "raster";
	public const string Scale = "scale";
	public const string Strength = "strength";

	public static readonly IReadOnlyDictionary<ImageCommandKind, string> ByKind = new Dictionary<ImageCommandKind, string>
	{
		[ImageCommandKind.Waaw] = "waaw",
		[ImageCommandKind.Woow] = "woow",
		[ImageCommandKind.Haah] = "haah",
		[ImageCommandKind.Hooh] = "hooh",
		[ImageCommandKind.Reverse] = "reverse",
		[ImageCommandKind.GifSpeed] = "gifspeed",
		[ImageCommandKind.NeedsMoreJpeg] = "needsmorejpeg",
		[ImageCommandKind.Mandala] = "mandala",
		[ImageCommandKind.Memeify] = "memeify",
		[ImageCommandKind.Squoosh] = "squoosh",
		[ImageCommandKind.Squooshing] = "squooshing",
		[ImageCommandKind.Undo] = "undo"
	};
}
