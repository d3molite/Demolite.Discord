using Demolite.Discord.Core.Bot.Handlers.Feedback;
using Microsoft.Extensions.DependencyInjection;
using NetCord.Hosting.Gateway;

namespace Demolite.Discord.Core.Extensions;

public static class HandlerExtensions
{
    public static void RegisterFeedbackServices(this IServiceCollection collection)
    {
        collection.AddGatewayHandler<FeedbackRegistrationHandler>();
        collection.AddGatewayHandler<FeedbackInteractionHandler>();
    }
}