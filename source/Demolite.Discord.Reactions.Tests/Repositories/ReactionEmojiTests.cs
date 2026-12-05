using Demolite.Discord.Reactions.Repositories;

namespace Demolite.Discord.Reactions.Tests.Repositories;

[TestClass]
public class ReactionEmojiTests
{
	[TestMethod]
	public void Parse_CustomEmoji_ReturnsNameAndId()
	{
		var emoji = ReactionEmoji.Parse("<:caggtus:1050301244700373002>");

		Assert.AreEqual("caggtus", emoji.Name);
		Assert.AreEqual(1050301244700373002ul, emoji.Id);
	}

	[TestMethod]
	public void Parse_AnimatedCustomEmoji_ReturnsNameAndId()
	{
		var emoji = ReactionEmoji.Parse("<a:dance:123>");

		Assert.AreEqual("dance", emoji.Name);
		Assert.AreEqual(123ul, emoji.Id);
	}

	[TestMethod]
	public void Parse_StandardEmoji_ReturnsEmojiWithoutId()
	{
		var emoji = ReactionEmoji.Parse("🔥");

		Assert.AreEqual("🔥", emoji.Name);
		Assert.IsNull(emoji.Id);
	}
}
