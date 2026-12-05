using System.Globalization;
using System.Resources;
using Demolite.Discord.Core.Extensions;
using Demolite.Discord.Feedback.Interfaces;
using Demolite.Discord.Feedback.Resources;
using NetCord;
using NetCord.Rest;

namespace Demolite.Discord.Feedback.Handlers;

public static class FeedbackCommand
{
    public const string Name = "feedback";
    public const string ModalId = "feedback-modal";

    private const string TextInputId = "message";
    private const int MaxChunkLength = 1000;
    private const int MaxMessageLength = 4000;

    private static ResourceManager Resources => FeedbackResources.ResourceManager;

    public static SlashCommandProperties CreateProperties(string? culture) =>
        new(Name, Resources.GetResource(_ => FeedbackResources.Body_FeedbackCommandDescription, culture));

    public static ModalProperties CreateModal(string? culture) =>
        new(
            ModalId,
            Resources.GetResource(_ => FeedbackResources.Header_FeedbackModal, culture),
            [
                new LabelProperties(
                    Resources.GetResource(_ => FeedbackResources.Body_FeedbackOptionDescription, culture),
                    new TextInputProperties(TextInputId, TextInputStyle.Paragraph)
                    {
                        Required = true,
                        MaxLength = MaxMessageLength
                    })
            ]);

    public static string ReadText(ModalInteraction modal) =>
        modal.Data.Components
            .OfType<Label>()
            .Select(label => label.Component)
            .OfType<TextInput>()
            .Single(input => input.CustomId == TextInputId)
            .Value;

    /// <summary>
    /// Creates the private notice that tells the user how sending the feedback went.
    /// </summary>
    public static InteractionCallbackProperties Notice(FeedbackOutcome outcome, string? culture)
        => InteractionCallback.Message(new InteractionMessageProperties
        {
            Content = outcome switch
            {
                FeedbackOutcome.Sent => Resources.GetResource(_ => FeedbackResources.Body_FeedbackThanks, culture),
                FeedbackOutcome.NotAvailable => Resources.GetResource(_ => FeedbackResources.Body_FeedbackNotAvailable, culture),
                _ => Resources.GetResource(_ => FeedbackResources.Body_FeedbackFailed, culture)
            },
            Flags = MessageFlags.Ephemeral
        });

    /// <summary>
    /// Creates the feedback post that names the user and the UTC date, with the text split into numbered parts.
    /// </summary>
    public static MessageProperties CreateMessage(ulong userId, string text, DateTimeOffset sentAt, string? culture)
    {
        var chunks = SplitAtWordBorders(text, MaxChunkLength).ToList();

        return new MessageProperties
        {
            Content = Resources.GetResource(_ => FeedbackResources.Header_Feedback, culture)
                .Format($"<@{userId}>", sentAt.UtcDateTime.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture)),
            Embeds = chunks.Select((chunk, i) => CreateChunkEmbed(chunk, i + 1, chunks.Count)).ToList(),
            AllowedMentions = AllowedMentionsProperties.None
        };
    }

    private static EmbedProperties CreateChunkEmbed(string chunk, int index, int total) => new()
    {
        Title = $"{index}/{total}",
        Description = chunk
    };

    private static IEnumerable<string> SplitAtWordBorders(string text, int maxLength)
    {
        var remaining = text.AsMemory();
        while (remaining.Length > maxLength)
        {
            var splitIndex = remaining.Span[..(maxLength + 1)].LastIndexOf(' ');
            if (splitIndex <= 0)
                splitIndex = maxLength;

            yield return remaining[..splitIndex].ToString();
            remaining = remaining[splitIndex..].TrimStart();
        }

        yield return remaining.ToString();
    }
}