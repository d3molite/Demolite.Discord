using Demolite.Core.Models;
using Demolite.Discord.Core.Configuration;
using Demolite.Discord.Core.Interfaces;
using Demolite.Discord.Core.Services;
using NetCord.Rest;
using NSubstitute;

namespace Demolite.Discord.Core.Tests.Services;

[TestClass]
public class GuildCommandRegistrationServiceTests
{
	private const ulong GuildId = 1;
	private const ulong UnknownGuildId = 2;

	private IGuildCommandProvider _first = null!;
	private IGuildCommandProvider _second = null!;
	private IGuildCommandRepository _repository = null!;
	private GuildCommandRegistrationService _service = null!;

	[TestInitialize]
	public void Initialize()
	{
		_first = Substitute.For<IGuildCommandProvider>();
		_second = Substitute.For<IGuildCommandProvider>();
		_repository = Substitute.For<IGuildCommandRepository>();
		_repository.ReplaceAsync(default, null!).ReturnsForAnyArgs(Result.Success());

		_first.CommandsFor(Arg.Any<GuildConfig>()).Returns([new SlashCommandProperties("one", "d")]);
		_second.CommandsFor(Arg.Any<GuildConfig>()).Returns([new SlashCommandProperties("two", "d"), new SlashCommandProperties("three", "d")]);

		var guildConfigs = new Dictionary<ulong, GuildConfig> { [GuildId] = new() { Id = GuildId, Name = "Guild" } };
		_service = new GuildCommandRegistrationService(guildConfigs, [_first, _second], _repository);
	}

	[TestMethod]
	public async Task RegisterAsync_ConfiguredGuild_ReplacesWithCommandsOfAllFeaturesInOneRequest()
	{
		await _service.RegisterAsync(GuildId);

		await _repository.Received(1).ReplaceAsync(
			GuildId,
			Arg.Is<IReadOnlyList<ApplicationCommandProperties>>(commands =>
				commands.Select(command => command.Name).SequenceEqual(new[] { "one", "two", "three" })));
	}

	[TestMethod]
	public async Task RegisterAsync_NoFeatureProvidesCommands_ReplacesWithEmptyList()
	{
		_first.CommandsFor(Arg.Any<GuildConfig>()).Returns([]);
		_second.CommandsFor(Arg.Any<GuildConfig>()).Returns([]);

		await _service.RegisterAsync(GuildId);

		await _repository.Received(1).ReplaceAsync(GuildId, Arg.Is<IReadOnlyList<ApplicationCommandProperties>>(commands => commands.Count == 0));
	}

	[TestMethod]
	public async Task RegisterAsync_UnknownGuild_ReplacesNothing()
	{
		await _service.RegisterAsync(UnknownGuildId);

		await _repository.DidNotReceiveWithAnyArgs().ReplaceAsync(default, null!);
	}

	[TestMethod]
	public async Task RegisterAsync_ReplaceFails_DoesNotThrow()
	{
		_repository.ReplaceAsync(default, null!).ReturnsForAnyArgs(Result.Failure(new Error("Discord.Rejected", "Missing Access")));

		await _service.RegisterAsync(GuildId);
	}
}
