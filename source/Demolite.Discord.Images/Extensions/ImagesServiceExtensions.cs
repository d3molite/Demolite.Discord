using Demolite.Discord.Core.Extensions;
using Demolite.Discord.Images.Commands;
using Demolite.Discord.Images.Effects;
using Demolite.Discord.Images.Handlers;
using Demolite.Discord.Images.Interfaces;
using Demolite.Discord.Images.Models;
using Demolite.Discord.Images.Repositories;
using Demolite.Discord.Images.Services;
using Microsoft.Extensions.DependencyInjection;
using NetCord.Hosting.Gateway;

namespace Demolite.Discord.Images.Extensions;

public static class ImagesServiceExtensions
{
	/// <summary>
	/// Registers the services and handlers of the image commands feature.
	/// </summary>
	public static void AddImages(this IServiceCollection collection)
	{
		collection.AddSingleton<IChannelMessageRepository, ChannelMessageRepository>();
		collection.AddSingleton<IImageFinder, ImageFinder>();
		collection.AddHttpClient();
		collection.AddSingleton<IImageDownloadRepository, ImageDownloadRepository>();
		collection.AddSingleton<IImageLoader, ImageLoader>();
		collection.AddSingleton<IImageEncoder, ImageEncoder>();
		collection.AddSingleton<IMirrorEffect, MirrorEffect>();
		collection.AddSingleton<IReverseEffect, ReverseEffect>();
		collection.AddSingleton<ISpeedEffect, SpeedEffect>();
		collection.AddSingleton<IJpegEffect, JpegEffect>();
		collection.AddSingleton<IMandalaEffect, MandalaEffect>();
		collection.AddSingleton<IMemeLayout>(_ => new MemeLayout(Random.Shared));
		collection.AddSingleton<IMemeEffect, MemeEffect>();
		collection.AddSingleton<ISeamCarver, SeamCarver>();
		collection.AddSingleton<ISquooshEffect, SquooshEffect>();
		collection.AddSingleton<ISquooshingEffect, SquooshingEffect>();
		collection.AddSingleton<ImageEffects>();
		collection.AddSingleton<IImageCommandService, ImageCommandService>();
		collection.AddSingleton<IImageUndoService, ImageUndoService>();
		collection.AddGuildCommands<ImageCommandProvider>();
		collection.AddGatewayHandler<ImageCommandInteractionHandler>();
	}
}
