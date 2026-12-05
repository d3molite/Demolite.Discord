using Demolite.Discord.AntiSpam.Helpers;
using Demolite.Discord.Core.Configuration;
using Demolite.Discord.Logging.Interfaces;
using NetCord.Gateway;
using NetCord.Hosting.Gateway;
using NetCord.Rest;

namespace Demolite.Discord.AntiSpam.Handlers;

public class AntiSpamHandler : IMessageCreateGatewayHandler
{
	private readonly GatewayClient _client;
	private readonly AntiSpamHelper _helper;
	private readonly PeriodicTimer _cleanupTimer = new(TimeSpan.FromMinutes(4));

	public AntiSpamHandler(
		RestClient restClient,
		GatewayClient client,
		GuildConfig[] guildConfigs,
		ILoggingService loggingService
	)
	{
		_client = client;
		_helper = new AntiSpamHelper(guildConfigs, new SpamPunisher(restClient, loggingService));

		_ = RunCleanupAsync();
	}

	public ValueTask HandleAsync(Message message)
	{
		if (message.Author.Id != _client.Id)
			_helper.CheckForSpam(message);

		return ValueTask.CompletedTask;
	}

	private async Task RunCleanupAsync()
	{
		while (await _cleanupTimer.WaitForNextTickAsync())
			_helper.RemoveExpiredMessages();
	}
}
