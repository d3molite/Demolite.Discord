using Demolite.Discord.Core.Extensions;
using Demolite.Discord.Voice.Interfaces;
using Demolite.Discord.Voice.Resources;
using NetCord;
using NetCord.Rest;

namespace Demolite.Discord.Voice.Helpers;

public class VoiceChannelRenameMessageBuilder
{
    public const string ButtonId = "voice-rename";
    public const string ModalId = "voice-rename-modal";
    public const string InputId = "name";
    
    public static InteractionCallbackProperties NotInVoice(string? culture)
        => Ephemeral(VoiceResources.ResourceManager.GetResource(_ => VoiceResources.Body_VoiceRename_NotInVoice, culture));

    /// <summary>
    /// Creates the private notice that tells the user how the rename went.
    /// </summary>
    public static InteractionCallbackProperties Notice(VoiceRenameOutcome outcome, string? culture)
        => Ephemeral(outcome switch
        {
            VoiceRenameOutcome.Renamed => VoiceResources.ResourceManager.GetResource(_ => VoiceResources.Body_VoiceRename_Success, culture),
            VoiceRenameOutcome.NotAllowed => VoiceResources.ResourceManager.GetResource(_ => VoiceResources.Body_VoiceRename_NotInVoice, culture),
            VoiceRenameOutcome.EmptyName => VoiceResources.ResourceManager.GetResource(_ => VoiceResources.Body_VoiceRename_EmptyName, culture),
            VoiceRenameOutcome.LimitReached => VoiceResources.ResourceManager.GetResource(_ => VoiceResources.Body_VoiceRename_LimitReached, culture),
            _ => VoiceResources.ResourceManager.GetResource(_ => VoiceResources.Body_VoiceRename_Failed, culture)
        });

    private static InteractionCallbackProperties Ephemeral(string content)
        => InteractionCallback.Message(new InteractionMessageProperties { Content = content, Flags = MessageFlags.Ephemeral });

    public static MessageProperties Create(string? culture) => new()
    {
        Content = VoiceResources.ResourceManager.GetResource(_ => VoiceResources.Body_VoiceRename_Message, culture),
        Components =
        [
            new ActionRowProperties(
            [
                new ButtonProperties(
                    ButtonId,
                    VoiceResources.ResourceManager.GetResource(_ => VoiceResources.Header_VoiceRename_Button, culture),
                    ButtonStyle.Primary)
            ])
        ]
    };
    
    public static ModalProperties CreateModal(string? culture, string currentName) => new(
        ModalId,
        VoiceResources.ResourceManager.GetResource(_ => VoiceResources.Header_VoiceRename_Modal, culture),
        [
            new LabelProperties(
                VoiceResources.ResourceManager.GetResource(_ => VoiceResources.Header_VoiceRename_Input, culture),
                new TextInputProperties(InputId, TextInputStyle.Short)
                {
                    Value = currentName,
                    Required = true,
                    MinLength = 1,
                    MaxLength = 90
                })
        ]);
}