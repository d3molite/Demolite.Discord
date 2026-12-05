using Demolite.Discord.Images.Effects;
using Demolite.Discord.Images.Interfaces;
using Demolite.Discord.Images.Models;
using Demolite.Discord.Images.Repositories;
using Demolite.Discord.Images.Services;
using Microsoft.Extensions.DependencyInjection;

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
		collection.AddHttpClient<IImageDownloadRepository, ImageDownloadRepository>();
		collection.AddTransient<IImageLoader, ImageLoader>();
		collection.AddSingleton<IImageEncoder, ImageEncoder>();
		collection.AddSingleton<IMirrorEffect, MirrorEffect>();
		collection.AddSingleton<IReverseEffect, ReverseEffect>();
		collection.AddSingleton<ISpeedEffect, SpeedEffect>();
		collection.AddSingleton<IJpegEffect, JpegEffect>();
		collection.AddSingleton<IMandalaEffect, MandalaEffect>();
		collection.AddSingleton<IMemeLayout>(_ => new MemeLayout(Random.Shared));
		collection.AddSingleton<IMemeEffect, MemeEffect>();
		collection.AddSingleton<ImageEffects>();
		collection.AddTransient<IImageCommandService, ImageCommandService>();
	}
}
