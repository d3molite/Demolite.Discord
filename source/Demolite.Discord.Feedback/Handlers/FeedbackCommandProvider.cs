using Demolite.Discord.Core.Configuration;
using Demolite.Discord.Core.Interfaces;
using NetCord.Rest;

namespace Demolite.Discord.Feedback.Handlers;

public sealed class FeedbackCommandProvider : IGuildCommandProvider
{
	/// <summary>
	/// Returns the feedback command for guilds with a feedback channel, and no command for all others.
	/// </summary>
	public IEnumerable<ApplicationCommandProperties> CommandsFor(GuildConfig guild)
		=> guild.ToolsConfig?.FeedbackChannelId is null ? [] : [FeedbackCommand.CreateProperties(guild.LoggingCulture)];
}
