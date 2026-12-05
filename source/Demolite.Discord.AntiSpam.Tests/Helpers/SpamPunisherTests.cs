using Demolite.Core.Models;
using Demolite.Discord.AntiSpam.Helpers;
using Demolite.Discord.AntiSpam.Interfaces;
using Demolite.Discord.Logging.Interfaces;
using Demolite.Discord.TestBase;
using Microsoft.Extensions.Time.Testing;
using NetCord;
using NetCord.Gateway;
using NSubstitute;

namespace Demolite.Discord.AntiSpam.Tests.Helpers;

[TestClass]
public class SpamPunisherTests
{
	private const ulong GuildId = 1;
	private const ulong FirstChannelId = 55;
	private const ulong SecondChannelId = 56;

	private static readonly DateTimeOffset UtcNow = new(2026, 12, 5, 12, 0, 0, TimeSpan.Zero);
	private static readonly Error Rejection = new("Discord.Rejected", "Missing Permissions");

	private IModerationRepository _repository = null!;
	private ILoggingService _loggingService = null!;
	private SpamPunisher _punisher = null!;
	private User _user = null!;

	[TestInitialize]
	public void Initialize()
	{
		_repository = Substitute.For<IModerationRepository>();
		_loggingService = Substitute.For<ILoggingService>();
		_punisher = new SpamPunisher(_repository, _loggingService, new FakeTimeProvider(UtcNow));
		_user = new TestMessageBuilder().ByAuthor(500).Build().Author;

		_repository.TimeOutAsync(default, default, default, null!).ReturnsForAnyArgs(Result.Success());
		_repository.DeleteMessagesAsync(default, null!).ReturnsForAnyArgs(Result.Success());
	}

	[TestMethod]
	public async Task TimeOutAsync_AnyUser_TimesOutForThreeDays()
	{
		await _punisher.TimeOutAsync(GuildId, _user);

		await _repository.Received(1).TimeOutAsync(GuildId, _user.Id, UtcNow.AddDays(3), Arg.Any<string>());
	}

	[TestMethod]
	public async Task TimeOutAsync_RepositorySucceeds_LogsTimeout()
	{
		await _punisher.TimeOutAsync(GuildId, _user);

		await _loggingService.Received(1).LogUserTimedOut(GuildId, _user);
	}

	[TestMethod]
	public async Task TimeOutAsync_RepositoryFails_LogsTimeoutFailedWithReason()
	{
		_repository.TimeOutAsync(default, default, default, null!).ReturnsForAnyArgs(Result.Failure(Rejection));

		await _punisher.TimeOutAsync(GuildId, _user);

		await _loggingService.Received(1).LogTimeoutFailed(GuildId, _user, "Missing Permissions");
		await _loggingService.DidNotReceiveWithAnyArgs().LogUserTimedOut(default, null!);
	}

	[TestMethod]
	public async Task DeleteMessagesAsync_MessagesInTwoChannels_DeletesPerChannel()
	{
		Message[] messages = [Message(1, FirstChannelId), Message(2, SecondChannelId), Message(3, FirstChannelId)];

		await _punisher.DeleteMessagesAsync(GuildId, _user, messages);

		await _repository.Received(1).DeleteMessagesAsync(FirstChannelId, Arg.Is<IReadOnlyList<ulong>>(ids => ids.SequenceEqual(new ulong[] { 1, 3 })));
		await _repository.Received(1).DeleteMessagesAsync(SecondChannelId, Arg.Is<IReadOnlyList<ulong>>(ids => ids.SequenceEqual(new ulong[] { 2 })));
	}

	[TestMethod]
	public async Task DeleteMessagesAsync_RepositoryFails_LogsDeletionFailedWithChannelAndReason()
	{
		_repository.DeleteMessagesAsync(default, null!).ReturnsForAnyArgs(Result.Failure(Rejection));

		await _punisher.DeleteMessagesAsync(GuildId, _user, [Message(1, FirstChannelId)]);

		await _loggingService.Received(1).LogSpamDeletionFailed(GuildId, _user, FirstChannelId, "Missing Permissions");
	}

	private static Message Message(ulong id, ulong channelId)
		=> new TestMessageBuilder().InGuild(GuildId).InChannel(channelId).WithId(id).Build();
}
