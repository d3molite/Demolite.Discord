using Demolite.Discord.Core.Configuration;
using Demolite.Discord.Core.Extensions;
using Demolite.Discord.Feedback.Handlers;
using Demolite.Discord.Feedback.Interfaces;
using Demolite.Discord.Logging.Interfaces;
using NetCord;

namespace Demolite.Discord.Feedback.Services;

public sealed class FeedbackService(
	Dictionary<ulong, GuildConfig> guildConfigs,
	IFeedbackRepository repository,
	ILoggingService loggingService,
	TimeProvider timeProvider) : IFeedbackService
{
	/// <summary>
	/// Returns whether the guild has a feedback channel.
	/// </summary>
	public bool IsAvailable(ulong guildId)
		=> FindFeedbackChannelId(guildId) is not null;

	/// <summary>
	/// Posts the user's feedback to the guild's feedback channel and tells how it went.
	/// A failed post is logged in the guild's critical log channel.
	/// </summary>
	public async Task<FeedbackOutcome> SendAsync(ulong guildId, User user, string text)
	{
		if (FindFeedbackChannelId(guildId) is not { } channelId)
			return FeedbackOutcome.NotAvailable;

		var message = FeedbackCommand.CreateMessage(
			user.Id, text, timeProvider.GetUtcNow(), guildConfigs.GetLoggingCulture(guildId));
		var result = await repository.PostAsync(channelId, message);

		if (result.IsSuccess)
			return FeedbackOutcome.Sent;

		await loggingService.LogFeedbackFailed(guildId, user, result.Error!.Message);
		return FeedbackOutcome.Failed;
	}

	/// <summary>
	/// Returns the feedback channel of the guild, or no value when it is not configured.
	/// </summary>
	private ulong? FindFeedbackChannelId(ulong guildId)
		=> guildConfigs.GetValueOrDefault(guildId)?.ToolsConfig?.FeedbackChannelId;
}
