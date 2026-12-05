using Demolite.Core.Models;
using NetCord.Rest;

namespace Demolite.Discord.Feedback.Interfaces;

public interface IFeedbackRepository
{
	/// <summary>
	/// Posts the feedback message to the channel.
	/// </summary>
	public Task<Result> PostAsync(ulong channelId, MessageProperties message);
}
