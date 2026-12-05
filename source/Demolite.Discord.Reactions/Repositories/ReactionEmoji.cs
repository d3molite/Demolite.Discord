using System.Text.RegularExpressions;
using NetCord.Rest;

namespace Demolite.Discord.Reactions.Repositories;

public static partial class ReactionEmoji
{
	/// <summary>
	/// Creates the reaction emoji from a custom emoji in the form &lt;:name:id&gt; or &lt;a:name:id&gt;, or from a standard emoji.
	/// </summary>
	public static ReactionEmojiProperties Parse(string emoji)
	{
		var custom = CustomEmoji().Match(emoji);

		return custom.Success
			? new ReactionEmojiProperties(custom.Groups["name"].Value, ulong.Parse(custom.Groups["id"].Value))
			: new ReactionEmojiProperties(emoji);
	}

	[GeneratedRegex(@"^<a?:(?<name>\w+):(?<id>\d+)>$")]
	private static partial Regex CustomEmoji();
}
