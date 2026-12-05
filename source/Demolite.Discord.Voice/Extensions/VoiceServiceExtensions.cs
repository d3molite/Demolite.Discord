using Demolite.Discord.Voice.Cache;
using Demolite.Discord.Voice.Handlers;
using Demolite.Discord.Voice.Helpers;
using Microsoft.Extensions.DependencyInjection;
using NetCord.Hosting.Gateway;

namespace Demolite.Discord.Voice.Extensions;

public static class VoiceServiceExtensions
{
    /// <summary>
    /// Registers the services and gateway handlers of the voice channel feature.
    /// </summary>
    public static void AddVoice(this IServiceCollection collection)
    {
        collection.AddSingleton<VoiceStateCache>();
        collection.AddSingleton<VoiceChannelCache>();
        collection.AddSingleton<VoiceChannelCleaner>();
        collection.AddGatewayHandler<CustomVoiceChannelHandler>();
        collection.AddGatewayHandler<VoiceChannelRecoveryHandler>();
        collection.AddSingleton<VoiceChannelRenameAccessChecker>();
    }
}
