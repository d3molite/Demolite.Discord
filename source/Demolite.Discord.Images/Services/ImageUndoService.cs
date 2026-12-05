using Demolite.Core.Models;
using Demolite.Discord.Images.Interfaces;
using Demolite.Discord.Images.Models;
using NetCord.Rest;

namespace Demolite.Discord.Images.Services;

public sealed class ImageUndoService(IChannelMessageRepository repository) : IImageUndoService
{
	private const int SearchedMessages = 10;

	/// <summary>
	/// Deletes the newest message in the last ten messages that the application posted as a command result with an attachment.
	/// </summary>
	public async Task<Result> UndoAsync(ulong channelId, ulong applicationId)
	{
		var messages = await repository.GetLatestMessagesAsync(channelId, SearchedMessages);

		if (!messages.IsSuccess)
			return UndoFailed();

		var botImage = messages.Value!.FirstOrDefault(message => IsImageResultOf(message, applicationId));

		if (botImage is null)
			return Result.Failure(new Error(ImageErrors.NoBotImage, "No image of the bot found."));

		var deleted = await repository.DeleteMessageAsync(channelId, botImage.Id);
		return deleted.IsSuccess ? Result.Success() : UndoFailed();
	}

	private static bool IsImageResultOf(RestMessage message, ulong applicationId)
		=> message.InteractionMetadata is not null
			&& message.ApplicationId == applicationId
			&& message.Attachments.Count > 0;

	private static Result UndoFailed() => Result.Failure(new Error(ImageErrors.UndoFailed, "The image could not be removed."));
}
