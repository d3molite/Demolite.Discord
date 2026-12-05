using System.Diagnostics.CodeAnalysis;
using NetCord.Gateway;

namespace Demolite.Discord.AntiSpam.Helpers;

public static class SpamDetector
{
	private const int MaxIdenticalMessages = 5;

	/// <summary>
	/// Finds a text, attachment set or sticker that is repeated too often in the messages.
	/// </summary>
	public static bool TryDetect(IReadOnlyCollection<Message> messages, [NotNullWhen(true)] out SpamPattern? pattern)
	{
		pattern = messages
			.SelectMany(SpamPattern.From)
			.Distinct()
			.FirstOrDefault(candidate => messages.Count(candidate.Matches) > MaxIdenticalMessages);

		return pattern is not null;
	}
}
