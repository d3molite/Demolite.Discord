using Demolite.Discord.AntiSpam.Helpers;
using Demolite.Discord.TestBase;
using NetCord.Gateway;

namespace Demolite.Discord.AntiSpam.Tests.Helpers;

[TestClass]
public class SpamDetectorTests
{
	[TestMethod]
	public void TryDetect_SixIdenticalTexts_ReturnsTextPattern()
	{
		var messages = Messages(6, (builder, _) => builder.WithContent("spam"));

		var detected = SpamDetector.TryDetect(messages, out var pattern);

		Assert.IsTrue(detected);
		Assert.AreEqual(new SpamPattern(SpamPatternKind.Text, "spam"), pattern);
	}

	[TestMethod]
	public void TryDetect_FiveIdenticalTexts_ReturnsFalse()
	{
		var messages = Messages(5, (builder, _) => builder.WithContent("spam"));

		var detected = SpamDetector.TryDetect(messages, out _);

		Assert.IsFalse(detected);
	}

	[TestMethod]
	public void TryDetect_SameFileNamesWithDifferentSizes_ReturnsFalse()
	{
		var messages = Messages(6, (builder, i) => builder.WithAttachment("image.png", 100 + i));

		var detected = SpamDetector.TryDetect(messages, out _);

		Assert.IsFalse(detected);
	}

	[TestMethod]
	public void TryDetect_SameFileNamesAndSizes_ReturnsAttachmentPattern()
	{
		var messages = Messages(6, (builder, _) => builder.WithAttachment("image.png", 100));

		var detected = SpamDetector.TryDetect(messages, out var pattern);

		Assert.IsTrue(detected);
		Assert.AreEqual(SpamPatternKind.Attachments, pattern!.Kind);
	}

	[TestMethod]
	public void TryDetect_SixSameStickers_ReturnsStickerPattern()
	{
		var messages = Messages(6, (builder, _) => builder.WithSticker(7));

		var detected = SpamDetector.TryDetect(messages, out var pattern);

		Assert.IsTrue(detected);
		Assert.AreEqual(SpamPatternKind.Sticker, pattern!.Kind);
	}

	private static List<Message> Messages(int count, Func<TestMessageBuilder, int, TestMessageBuilder> configure)
		=> Enumerable.Range(1, count)
			.Select(i => configure(new TestMessageBuilder().WithId((ulong)i), i).Build())
			.ToList();
}
