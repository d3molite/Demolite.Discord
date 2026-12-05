using System.Resources;
using Demolite.Discord.Core.Extensions;
using Demolite.Discord.Images.Models;
using Demolite.Discord.Images.Resources;
using NetCord;
using NetCord.Rest;

namespace Demolite.Discord.Images.Commands;

public static class ImageNotices
{
	private static ResourceManager Resources => ImageResources.ResourceManager;

	/// <summary>
	/// Creates the private notice for the error code, in the guild's language.
	/// </summary>
	public static InteractionMessageProperties For(string errorCode, string? culture)
		=> new() { Content = TextFor(errorCode, culture), Flags = MessageFlags.Ephemeral };

	/// <summary>
	/// Returns the notice text for the error code. Errors from loading or reading the image share one text.
	/// </summary>
	public static string TextFor(string errorCode, string? culture) => errorCode switch
	{
		ImageErrors.NotFound => Resources.GetResource(_ => ImageResources.Body_Notice_NotFound, culture),
		ImageErrors.TooLarge or ImageErrors.TooManyFrames => Resources.GetResource(_ => ImageResources.Body_Notice_TooLarge, culture),
		ImageErrors.NotAnimated => Resources.GetResource(_ => ImageResources.Body_Notice_NotAnimated, culture),
		ImageErrors.NotStill => Resources.GetResource(_ => ImageResources.Body_Notice_NotStill, culture),
		ImageErrors.InvalidOption => Resources.GetResource(_ => ImageResources.Body_Notice_InvalidOption, culture),
		ImageErrors.ResultTooLarge => Resources.GetResource(_ => ImageResources.Body_Notice_ResultTooLarge, culture),
		ImageErrors.PostFailed => Resources.GetResource(_ => ImageResources.Body_Notice_PostFailed, culture),
		ImageErrors.NoBotImage => Resources.GetResource(_ => ImageResources.Body_Notice_NoBotImage, culture),
		ImageErrors.UndoFailed => Resources.GetResource(_ => ImageResources.Body_Notice_UndoFailed, culture),
		_ => Resources.GetResource(_ => ImageResources.Body_Notice_Unreadable, culture)
	};

	/// <summary>
	/// Returns the notice text that the image was removed.
	/// </summary>
	public static string UndoneText(string? culture) => Resources.GetResource(_ => ImageResources.Body_Notice_Undone, culture);
}
