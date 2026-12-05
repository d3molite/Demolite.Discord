using Demolite.Discord.Core.Configuration;
using Demolite.Discord.Core.Extensions;
using Demolite.Discord.Feedback.Interfaces;
using NetCord;
using NetCord.Hosting.Gateway;
using NetCord.Rest;

namespace Demolite.Discord.Feedback.Handlers;

public class FeedbackInteractionHandler(
    Dictionary<ulong, GuildConfig> guildConfigs,
    IFeedbackService feedbackService) : IInteractionCreateGatewayHandler
{
    public async ValueTask HandleAsync(Interaction interaction)
    {
        if (interaction.GuildId is not { } guildId)
            return;

        switch (interaction)
        {
            case SlashCommandInteraction { Data.Name: FeedbackCommand.Name } command:
                await ShowModalAsync(command, guildId);
                break;
            case ModalInteraction { Data.CustomId: FeedbackCommand.ModalId } modal:
                await SendFeedbackAsync(modal, guildId);
                break;
        }
    }

    /// <summary>
    /// Opens the feedback form, or tells the user privately that feedback is not available.
    /// </summary>
    private async Task ShowModalAsync(SlashCommandInteraction command, ulong guildId)
    {
        var culture = guildConfigs.GetLoggingCulture(guildId);

        var response = feedbackService.IsAvailable(guildId)
            ? InteractionCallback.Modal(FeedbackCommand.CreateModal(culture))
            : FeedbackCommand.Notice(FeedbackOutcome.NotAvailable, culture);

        await command.SendResponseAsync(response);
    }

    /// <summary>
    /// Sends the entered feedback and tells the user privately how it went.
    /// </summary>
    private async Task SendFeedbackAsync(ModalInteraction modal, ulong guildId)
    {
        var outcome = await feedbackService.SendAsync(guildId, modal.User, FeedbackCommand.ReadText(modal));

        await modal.SendResponseAsync(FeedbackCommand.Notice(outcome, guildConfigs.GetLoggingCulture(guildId)));
    }
}
