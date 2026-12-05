using Demolite.Discord.Core.Configuration;
using Demolite.Discord.Core.Extensions;
using Demolite.Discord.Voice.Helpers;
using Demolite.Discord.Voice.Interfaces;
using NetCord;
using NetCord.Services.ComponentInteractions;

namespace Demolite.Discord.Voice.Modules;

public sealed class VoiceChannelRenameModal(
    Dictionary<ulong, GuildConfig> guildConfigs,
    IVoiceRenameService renameService) : ComponentInteractionModule<ModalInteractionContext>
{
    [ComponentInteraction(VoiceChannelRenameMessageBuilder.ModalId)]
    public async Task RenameAsync()
    {
        if (Context.Interaction.GuildId is not { } guildId)
            return;

        var outcome = await renameService.RenameAsync(guildId, Context.Channel.Id, Context.User.Id, ReadEnteredName());
        var culture = guildConfigs.GetLoggingCulture(guildId);

        await Context.Interaction.SendResponseAsync(VoiceChannelRenameMessageBuilder.Notice(outcome, culture));
    }

    private string ReadEnteredName()
        => Context.Components
            .OfType<Label>()
            .Select(label => label.Component)
            .OfType<TextInput>()
            .Single(input => input.CustomId == VoiceChannelRenameMessageBuilder.InputId)
            .Value;
}
