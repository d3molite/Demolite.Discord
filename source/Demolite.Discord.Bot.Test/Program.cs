using Demolite.Discord.AntiSpam.Extensions;
using Demolite.Discord.BanSync.Extensions;
using Demolite.Discord.BotIdentity.Extensions;
using Demolite.Discord.Core.Configuration;
using Demolite.Discord.Feedback.Extensions;
using Demolite.Discord.Images.Extensions;
using Demolite.Discord.Logging.Extensions;
using Demolite.Discord.Reactions.Extensions;
using Demolite.Discord.Voice.Extensions;
using Demolite.Discord.Voice.Modules;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NetCord;
using NetCord.Gateway;
using NetCord.Hosting.Gateway;
using NetCord.Hosting.Services;
using NetCord.Hosting.Services.ComponentInteractions;
using NetCord.Services.ComponentInteractions;
using Serilog;

Log.Logger = new LoggerConfiguration().WriteTo.Console().CreateLogger();

var builder = Host.CreateApplicationBuilder(args);

builder.GetAndRegisterConfigs();

var discordConfig = builder.GetDiscordConfig();

builder.Services.AddDiscordGateway(options 
	=>
	{
		options.Intents = GatewayIntents.GuildMessages | GatewayIntents.MessageContent | GatewayIntents.AllNonPrivileged | GatewayIntents.GuildUsers;
		options.Presence = discordConfig.CreatePresence();
	}
);



builder.Services.AddBotIdentity();

builder.Services.AddModerationLogging();
builder.Services.AddAntiSpam();
builder.Services.AddBanSync();

builder.Services.AddComponentInteractions<ModalInteraction, ModalInteractionContext>();
builder.Services.AddComponentInteractions<ButtonInteraction, ButtonInteractionContext>();
builder.Services.AddVoice();
builder.Services.AddFeedback();
builder.Services.AddImages();
builder.Services.AddReactions();

var host = builder.Build();
host.AddModules(typeof(VoiceChannelRenameButtonModule).Assembly);

await host.RunAsync();