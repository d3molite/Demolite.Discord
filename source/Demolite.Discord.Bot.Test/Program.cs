using Demolite.Discord.Core.Bot.Handlers;
using Demolite.Discord.Core.Bot.Modules;
using Demolite.Discord.Core.Configuration;
using Demolite.Discord.Core.Extensions;
using Demolite.Discord.Core.Helpers.Cache;
using Demolite.Discord.Core.Helpers.Voice;
using Demolite.Discord.Core.Interfaces;
using Demolite.Discord.Core.Services;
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



builder.Services.AddSingleton<ChannelMessageCache>();
builder.Services.AddGatewayHandler<MessageCreateHandler>();
builder.Services.AddSingleton<ILoggingService, LoggingService>();
builder.Services.AddGatewayHandler<AntiSpamHandler>();
builder.Services.AddGatewayHandler<MessageDeleteHandler>();
builder.Services.AddGatewayHandler<MessageDeleteBulkHandler>();
builder.Services.AddGatewayHandler<MessageEditHandler>();
builder.Services.AddGatewayHandler<UserBanAddHandler>();
builder.Services.AddGatewayHandler<UserBanRemoveHandler>();

builder.Services.AddComponentInteractions<ModalInteraction, ModalInteractionContext>();
builder.Services.AddComponentInteractions<ButtonInteraction, ButtonInteractionContext>();
builder.Services.RegisterVoiceServices();

var host = builder.Build();
host.AddModules(typeof(VoiceChannelRenameButtonModule).Assembly);

await host.RunAsync();