using Demolite.Discord.Core.Configuration;
using Demolite.Discord.Images.Commands;
using NetCord.Rest;

namespace Demolite.Discord.Images.Tests.Commands;

[TestClass]
public class ImageCommandProviderTests
{
	private readonly ImageCommandProvider _provider = new();

	[TestMethod]
	public void CommandsFor_AnyGuild_ReturnsAllNineImageCommands()
	{
		var commands = _provider.CommandsFor(Guild(null)).Select(command => command.Name).ToArray();

		CollectionAssert.AreEquivalent(
			new[] { "waaw", "woow", "haah", "hooh", "reverse", "gifspeed", "needsmorejpeg", "mandala", "memeify" },
			commands);
	}

	[TestMethod]
	[DataRow(null, "grid")]
	[DataRow("de", "raster")]
	public void CommandsFor_AnyLanguage_NamesGridOptionInGuildLanguage(string? culture, string optionName)
	{
		var memeify = (SlashCommandProperties)_provider.CommandsFor(Guild(culture)).Single(command => command.Name == "memeify");

		Assert.IsTrue(memeify.Options!.Any(option => option.Name == optionName));
	}

	private static GuildConfig Guild(string? culture) => new() { Id = 1, Name = "Guild", LoggingCulture = culture };
}
