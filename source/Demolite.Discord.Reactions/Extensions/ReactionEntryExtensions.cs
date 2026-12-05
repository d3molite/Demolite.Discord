using Demolite.Discord.Core.Configuration;

namespace Demolite.Discord.Reactions.Extensions;

public static class ReactionEntryExtensions
{
	/// <summary>
	/// Returns whether the entry has a reply text or an emoji to react with.
	/// </summary>
	public static bool HasReaction(this ReactionEntry entry)
		=> !string.IsNullOrEmpty(entry.Reply) || !string.IsNullOrEmpty(entry.Emoji);
}
