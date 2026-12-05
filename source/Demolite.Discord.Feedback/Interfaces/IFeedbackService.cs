using NetCord;

namespace Demolite.Discord.Feedback.Interfaces;

public enum FeedbackOutcome
{
	Sent,
	NotAvailable,
	Failed
}

public interface IFeedbackService
{
	/// <summary>
	/// Returns whether the guild has a feedback channel.
	/// </summary>
	public bool IsAvailable(ulong guildId);

	/// <summary>
	/// Posts the user's feedback to the guild's feedback channel and tells how it went.
	/// </summary>
	public Task<FeedbackOutcome> SendAsync(ulong guildId, User user, string text);
}
