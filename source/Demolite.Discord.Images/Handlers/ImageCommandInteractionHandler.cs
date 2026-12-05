using System.Net;
using Demolite.Discord.Core.Configuration;
using Demolite.Discord.Core.Extensions;
using Demolite.Discord.Images.Commands;
using Demolite.Discord.Images.Interfaces;
using Demolite.Discord.Images.Models;
using NetCord;
using NetCord.Hosting.Gateway;
using NetCord.Rest;
using Serilog;

namespace Demolite.Discord.Images.Handlers;

public sealed class ImageCommandInteractionHandler(
	Dictionary<ulong, GuildConfig> guildConfigs,
	IImageCommandService commandService,
	IImageUndoService undoService) : IInteractionCreateGatewayHandler
{
	private const int RequestEntityTooLargeCode = 40005;

	/// <summary>
	/// Runs image commands. The edited image is posted publicly, errors are shown privately.
	/// </summary>
	public async ValueTask HandleAsync(Interaction interaction)
	{
		if (interaction is not SlashCommandInteraction { GuildId: { } guildId } slashCommand)
			return;

		var options = slashCommand.Data.Options.ToDictionary(option => option.Name, option => option.Value ?? string.Empty);

		if (!ImageCommandParser.TryParse(slashCommand.Data.Name, options, out var command))
			return;

		var culture = guildConfigs.GetLoggingCulture(guildId);

		if (command.Kind == ImageCommandKind.Undo)
		{
			await UndoAsync(slashCommand, culture);
			return;
		}

		await slashCommand.SendResponseAsync(InteractionCallback.DeferredMessage());

		var errorCode = await RunAndPostAsync(slashCommand, command);

		if (errorCode is not null)
			await ReplaceWithNoticeAsync(slashCommand, errorCode, culture);
	}

	/// <summary>
	/// Removes the newest edited image of the bot and tells the user the outcome privately.
	/// </summary>
	private async Task UndoAsync(SlashCommandInteraction slashCommand, string? culture)
	{
		await slashCommand.SendResponseAsync(InteractionCallback.DeferredMessage(MessageFlags.Ephemeral));

		var result = await undoService.UndoAsync(slashCommand.Channel.Id, slashCommand.ApplicationId);
		var text = result.IsSuccess ? ImageNotices.UndoneText(culture) : ImageNotices.TextFor(result.Error!.Code, culture);

		await slashCommand.ModifyResponseAsync(message => message.Content = text);
	}

	/// <summary>
	/// Runs the command and posts the edited image as the response. Returns the error code when it fails.
	/// </summary>
	private async Task<string?> RunAndPostAsync(SlashCommandInteraction slashCommand, ImageCommand command)
	{
		try
		{
			var result = await commandService.RunAsync(command, slashCommand.Channel.Id, slashCommand.AttachmentSizeLimit);

			if (!result.IsSuccess)
				return result.Error!.Code;

			await PostImageAsync(slashCommand, result.Value!);
			return null;
		}
		catch (RestException exception) when (IsTooLarge(exception))
		{
			return ImageErrors.ResultTooLarge;
		}
		catch (Exception exception)
		{
			Log.Error(exception, "Image command {Command} failed", slashCommand.Data.Name);
			return ImageErrors.PostFailed;
		}
	}

	private static async Task PostImageAsync(SlashCommandInteraction slashCommand, EncodedImage image)
	{
		using var stream = new MemoryStream(image.Data);
		await slashCommand.ModifyResponseAsync(message =>
			message.Attachments = [new AttachmentProperties($"image.{image.Extension}", stream)]);
	}

	/// <summary>
	/// Removes the public "thinking" response and sends the notice privately instead.
	/// </summary>
	private static async Task ReplaceWithNoticeAsync(SlashCommandInteraction slashCommand, string errorCode, string? culture)
	{
		await slashCommand.DeleteResponseAsync();
		await slashCommand.SendFollowupMessageAsync(ImageNotices.For(errorCode, culture));
	}

	private static bool IsTooLarge(RestException exception)
		=> exception.StatusCode == HttpStatusCode.RequestEntityTooLarge || exception.Error?.Code == RequestEntityTooLargeCode;
}
