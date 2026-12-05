using Demolite.Discord.AntiSpam.Helpers;
using NetCord.Gateway;
using NetCord.Hosting.Gateway;

namespace Demolite.Discord.AntiSpam.Handlers;

public class AntiSpamHandler : IMessageCreateGatewayHandler
{
	private readonly GatewayClient _client;
	private readonly AntiSpamHelper _helper;
	private readonly PeriodicTimer _cleanupTimer = new(TimeSpan.FromMinutes(4));

	public AntiSpamHandler(GatewayClient client, AntiSpamHelper helper)
	{
		_client = client;
		_helper = helper;

		_ = RunCleanupAsync();
	}

	public ValueTask HandleAsync(Message message)
	{
		if (message.Author.Id != _client.Id)
			_ = _helper.CheckForSpam(message);

		return ValueTask.CompletedTask;
	}

	private async Task RunCleanupAsync()
	{
		while (await _cleanupTimer.WaitForNextTickAsync())
			_helper.RemoveExpiredMessages();
	}
}
