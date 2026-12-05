using Demolite.Discord.Core.Configuration;
using Demolite.Discord.Images.Commands;
using NetCord.Rest;

namespace Demolite.Discord.Images.Tests.Commands;

[TestClass]
public class ImageCommandProviderTests
{
	private readonly ImageCommandProvider _provider = new();

	[TestMethod]
	public void CommandsFor_AnyGuild_ReturnsAllImageCommands()
	{
		var commands = _provider.CommandsFor(Guild(null)).Select(command => command.Name).ToArray();

		CollectionAssert.AreEquivalent(
			new[] { "waaw", "woow", "haah", "hooh", "reverse", "gifspeed", "needsmorejpeg", "mandala", "memeify", "squoosh", "squooshing", "undo" },
			commands);
	}

	[TestMethod]
	[DataRow("squoosh")]
	[DataRow("squooshing")]
	public void CommandsFor_SquooshCommands_HaveOptionalScaleAndStrength(string name)
	{
		var command = (SlashCommandProperties)_provider.CommandsFor(Guild(null)).Single(command => command.Name == name);

		CollectionAssert.AreEqual(new[] { "scale", "strength" }, command.Options!.Select(option => option.Name).ToArray());
		Assert.IsTrue(command.Options!.All(option => option.Required != true));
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
