using NetCord.Gateway;

namespace Demolite.Discord.AntiSpam.Helpers;

public enum SpamPatternKind
{
	Text,
	Attachments,
	Sticker
}

public sealed record SpamPattern(SpamPatternKind Kind, string Key)
{
	/// <summary>
	/// Returns the patterns of the message: its text, its attachments and its sticker, where present.
	/// Attachments are identified by file name and size.
	/// </summary>
	public static IEnumerable<SpamPattern> From(Message message)
	{
		if (!string.IsNullOrEmpty(message.Content))
			yield return new SpamPattern(SpamPatternKind.Text, message.Content);

		if (message.Attachments.Count > 0)
			yield return new SpamPattern(SpamPatternKind.Attachments, AttachmentKey(message));

		if (message.Stickers.Count > 0)
			yield return new SpamPattern(SpamPatternKind.Sticker, message.Stickers[0].Id.ToString());
	}

	/// <summary>
	/// Tells whether the message has the same text, attachments or sticker as this pattern.
	/// </summary>
	public bool Matches(Message message) => From(message).Contains(this);

	private static string AttachmentKey(Message message)
		=> string.Join('|', message.Attachments.Select(attachment => $"{attachment.FileName}:{attachment.Size}"));
}
