using Demolite.Discord.Feedback.Handlers;
using Microsoft.Extensions.DependencyInjection;
using NetCord.Hosting.Gateway;

namespace Demolite.Discord.Feedback.Extensions;

public static class FeedbackServiceExtensions
{
    /// <summary>
    /// Registers the gateway handlers of the feedback feature.
    /// </summary>
    public static void AddFeedback(this IServiceCollection collection)
    {
        collection.AddGatewayHandler<FeedbackRegistrationHandler>();
        collection.AddGatewayHandler<FeedbackInteractionHandler>();
    }
}
