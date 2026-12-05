using Demolite.Discord.Voice.Cache;
using Demolite.Discord.Voice.Handlers;
using Demolite.Discord.Voice.Helpers;
using Demolite.Discord.Voice.Interfaces;
using Demolite.Discord.Voice.Repositories;
using Demolite.Discord.Voice.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using NetCord.Hosting.Gateway;

namespace Demolite.Discord.Voice.Extensions;

public static class VoiceServiceExtensions
{
    /// <summary>
    /// Registers the services and gateway handlers of the voice channel feature.
    /// </summary>
    public static void AddVoice(this IServiceCollection collection)
    {
        collection.TryAddSingleton(TimeProvider.System);
        collection.AddSingleton<VoiceStateCache>();
        collection.AddSingleton<VoiceChannelCache>();
        collection.AddSingleton<VoiceChannelCleaner>();
        collection.AddGatewayHandler<CustomVoiceChannelHandler>();
        collection.AddGatewayHandler<VoiceChannelRecoveryHandler>();
        collection.AddSingleton<IVoiceChannelRenameAccessChecker, VoiceChannelRenameAccessChecker>();
        collection.AddSingleton<IVoiceChannelRepository, VoiceChannelRepository>();
        collection.AddSingleton<IVoiceRenameService, VoiceRenameService>();
    }
}
