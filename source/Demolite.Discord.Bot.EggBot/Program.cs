using Demolite.Discord.BotIdentity.Extensions;
using Demolite.Discord.Core.Configuration;
using Demolite.Discord.Images.Extensions;
using Demolite.Discord.Reactions.Extensions;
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
		options.Intents = GatewayIntents.AllNonPrivileged | GatewayIntents.MessageContent;
		options.Presence = discordConfig.CreatePresence();
	}
);

builder.Services.AddBotIdentity();
builder.Services.AddImages();
builder.Services.AddReactions();

var host = builder.Build();

await host.RunAsync();
