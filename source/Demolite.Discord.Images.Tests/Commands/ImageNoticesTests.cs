using Demolite.Discord.Images.Commands;
using Demolite.Discord.Images.Models;

namespace Demolite.Discord.Images.Tests.Commands;

[TestClass]
public class ImageNoticesTests
{
	[TestMethod]
	[DataRow(ImageErrors.NotFound, "No image found in the last 10 messages.")]
	[DataRow(ImageErrors.TooLarge, "The image is larger than 25 MB or has more than 300 frames.")]
	[DataRow(ImageErrors.TooManyFrames, "The image is larger than 25 MB or has more than 300 frames.")]
	[DataRow(ImageErrors.NotAnimated, "This command needs an animated image.")]
	[DataRow(ImageErrors.NotStill, "This command needs a still image.")]
	[DataRow(ImageErrors.InvalidOption, "An option is outside its allowed range.")]
	[DataRow(ImageErrors.DownloadFailed, "The image could not be downloaded or read.")]
	[DataRow(ImageErrors.Unreadable, "The image could not be downloaded or read.")]
	[DataRow("Discord.Rejected", "The image could not be downloaded or read.")]
	[DataRow(ImageErrors.ResultTooLarge, "The result is too large to post.")]
	[DataRow(ImageErrors.PostFailed, "The image could not be posted.")]
	[DataRow(ImageErrors.NoBotImage, "No edited image of the bot found in the last 10 messages.")]
	[DataRow(ImageErrors.UndoFailed, "The image could not be removed.")]
	public void TextFor_AnyError_ReturnsEnglishNotice(string code, string expected)
	{
		Assert.AreEqual(expected, ImageNotices.TextFor(code, null));
	}

	[TestMethod]
	[DataRow(null, "The image was removed.")]
	[DataRow("de", "Das Bild wurde entfernt.")]
	public void UndoneText_AnyLanguage_ReturnsRemovedNotice(string? culture, string expected)
	{
		Assert.AreEqual(expected, ImageNotices.UndoneText(culture));
	}

	[TestMethod]
	public void TextFor_GermanGuild_ReturnsGermanNotice()
	{
		Assert.AreEqual("Dieser Befehl braucht ein animiertes Bild.", ImageNotices.TextFor(ImageErrors.NotAnimated, "de"));
	}
}
