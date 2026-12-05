using Demolite.Discord.AntiSpam.Extensions;
using Demolite.Discord.BanSync.Extensions;
using Demolite.Discord.Core.Bot.Handlers;
using Demolite.Discord.Core.Configuration;
using Demolite.Discord.Logging.Extensions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NetCord.Gateway;
using NetCord.Hosting.Gateway;
using Serilog;

Log.Logger = new LoggerConfiguration().WriteTo.Console()
	.CreateLogger();

var builder = Host.CreateApplicationBuilder(args);

builder.GetAndRegisterConfigs();

var discordConfig = builder.GetDiscordConfig();

builder.Services.AddDiscordGateway(options =>
	{
		options.Intents = GatewayIntents.GuildMessages | GatewayIntents.MessageContent | GatewayIntents.GuildUsers |
						GatewayIntents.GuildModeration;
		options.Presence = discordConfig.CreatePresence();
	}
);

builder.Services.AddModerationLogging();
builder.Services.AddAntiSpam();
builder.Services.AddBanSync();

builder.Services.AddGatewayHandler<NicknameChangeHandler>();

var host = builder.Build();

await host.RunAsync();