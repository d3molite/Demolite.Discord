using Demolite.Discord.Core.Configuration;
using Demolite.Discord.Reactions.Extensions;
using Demolite.Discord.Reactions.Interfaces;

namespace Demolite.Discord.Reactions.Services;

public sealed class ReactionService(
	Dictionary<ulong, GuildConfig> guildConfigs,
	IReactionRepository repository,
	Random random) : IReactionService
{
	private const int RollRange = 100;

	/// <summary>
	/// Finds the entries whose trigger is in the text, rolls once and reacts with the passing entry of the lowest chance.
	/// Ties and entries with both a reply and an emoji are decided at random. Failed reactions are ignored.
	/// </summary>
	public async Task ReactAsync(ulong guildId, ulong channelId, ulong messageId, string content)
	{
		var matches = MatchingEntries(guildId, content);

		if (matches.Count == 0)
			return;

		var roll = random.Next(RollRange);
		var passing = matches.Where(entry => roll < entry.Chance).ToList();

		if (passing.Count == 0)
			return;

		var entry = PickRarest(passing);

		if (ShouldReply(entry))
			await repository.ReplyAsync(channelId, messageId, entry.Reply!);
		else
			await repository.AddEmojiAsync(channelId, messageId, entry.Emoji!);
	}

	private List<ReactionEntry> MatchingEntries(ulong guildId, string content)
		=> guildConfigs.GetValueOrDefault(guildId)?.Reactions
			.Where(entry => entry.HasReaction() && content.Contains(entry.Trigger, StringComparison.OrdinalIgnoreCase))
			.ToList() ?? [];

	/// <summary>
	/// Returns the entry with the lowest chance. Several entries with that chance are decided at random.
	/// </summary>
	private ReactionEntry PickRarest(List<ReactionEntry> passing)
	{
		var lowestChance = passing.Min(entry => entry.Chance);
		var rarest = passing.Where(entry => entry.Chance == lowestChance).ToList();

		return rarest.Count == 1 ? rarest[0] : rarest[random.Next(rarest.Count)];
	}

	/// <summary>
	/// Returns whether the entry replies. An entry with both a reply and an emoji decides at random.
	/// </summary>
	private bool ShouldReply(ReactionEntry entry) => (entry.Reply, entry.Emoji) switch
	{
		({ Length: > 0 }, { Length: > 0 }) => random.Next(2) == 0,
		({ Length: > 0 }, _) => true,
		_ => false
	};
}
