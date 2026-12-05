using Demolite.Discord.Core.Configuration;
using Demolite.Discord.Feedback.Handlers;

namespace Demolite.Discord.Feedback.Tests.Handlers;

[TestClass]
public class FeedbackCommandProviderTests
{
	private readonly FeedbackCommandProvider _provider = new();

	[TestMethod]
	public void CommandsFor_GuildWithFeedbackChannel_ReturnsFeedbackCommand()
	{
		var guild = new GuildConfig { Id = 1, Name = "Guild", ToolsConfig = new ToolsConfig { FeedbackChannelId = 70 } };

		var commands = _provider.CommandsFor(guild).ToList();

		CollectionAssert.AreEqual(new[] { "feedback" }, commands.Select(command => command.Name).ToArray());
	}

	[TestMethod]
	public void CommandsFor_GuildWithoutFeedbackChannel_ReturnsNoCommand()
	{
		var guild = new GuildConfig { Id = 1, Name = "Guild", ToolsConfig = new ToolsConfig() };

		Assert.AreEqual(0, _provider.CommandsFor(guild).Count());
	}
}
