using Demolite.Discord.Core.Extensions;
using Demolite.Discord.Feedback.Handlers;
using Demolite.Discord.Feedback.Interfaces;
using Demolite.Discord.Feedback.Repositories;
using Demolite.Discord.Feedback.Services;
using Demolite.Discord.Logging.Extensions;
using Microsoft.Extensions.DependencyInjection;
using NetCord.Hosting.Gateway;

namespace Demolite.Discord.Feedback.Extensions;

public static class FeedbackServiceExtensions
{
    /// <summary>
    /// Registers the services and gateway handlers of the feedback feature.
    /// </summary>
    public static void AddFeedback(this IServiceCollection collection)
    {
        collection.AddLogService();
        collection.AddSingleton<IFeedbackRepository, FeedbackRepository>();
        collection.AddSingleton<IFeedbackService, FeedbackService>();
        collection.AddGuildCommands<FeedbackCommandProvider>();
        collection.AddGatewayHandler<FeedbackInteractionHandler>();
    }
}
