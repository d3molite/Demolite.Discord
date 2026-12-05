using System.Resources;
using Demolite.Discord.Core.Extensions;
using Demolite.Discord.Images.Models;
using Demolite.Discord.Images.Resources;
using NetCord;
using NetCord.Rest;

namespace Demolite.Discord.Images.Commands;

public static class ImageCommandDefinitions
{
	private static ResourceManager Resources => ImageResources.ResourceManager;

	/// <summary>
	/// Creates all image slash commands with descriptions and option names in the guild's language.
	/// </summary>
	public static IEnumerable<SlashCommandProperties> CreateAll(string? culture)
		=> ImageCommandNames.ByKind.Select(entry => new SlashCommandProperties(entry.Value, DescriptionOf(entry.Key, culture))
		{
			Options = [..OptionsOf(entry.Key, culture)]
		});

	private static string DescriptionOf(ImageCommandKind kind, string? culture) => kind switch
	{
		ImageCommandKind.Waaw => Resources.GetResource(_ => ImageResources.Body_Command_Waaw, culture),
		ImageCommandKind.Woow => Resources.GetResource(_ => ImageResources.Body_Command_Woow, culture),
		ImageCommandKind.Haah => Resources.GetResource(_ => ImageResources.Body_Command_Haah, culture),
		ImageCommandKind.Hooh => Resources.GetResource(_ => ImageResources.Body_Command_Hooh, culture),
		ImageCommandKind.Reverse => Resources.GetResource(_ => ImageResources.Body_Command_Reverse, culture),
		ImageCommandKind.GifSpeed => Resources.GetResource(_ => ImageResources.Body_Command_GifSpeed, culture),
		ImageCommandKind.NeedsMoreJpeg => Resources.GetResource(_ => ImageResources.Body_Command_NeedsMoreJpeg, culture),
		ImageCommandKind.Mandala => Resources.GetResource(_ => ImageResources.Body_Command_Mandala, culture),
		ImageCommandKind.Squoosh => Resources.GetResource(_ => ImageResources.Body_Command_Squoosh, culture),
		ImageCommandKind.Squooshing => Resources.GetResource(_ => ImageResources.Body_Command_Squooshing, culture),
		ImageCommandKind.Undo => Resources.GetResource(_ => ImageResources.Body_Command_Undo, culture),
		_ => Resources.GetResource(_ => ImageResources.Body_Command_Memeify, culture)
	};

	/// <summary>
	/// Returns the options of the command with the limits Discord enforces in the input field.
	/// </summary>
	private static IEnumerable<ApplicationCommandOptionProperties> OptionsOf(ImageCommandKind kind, string? culture) => kind switch
	{
		ImageCommandKind.GifSpeed =>
		[
			new ApplicationCommandOptionProperties(ApplicationCommandOptionType.Double, ImageCommandNames.Factor,
				Resources.GetResource(_ => ImageResources.Body_Option_Factor, culture))
			{
				Required = true, MinValue = 0.1, MaxValue = 10
			}
		],
		ImageCommandKind.Mandala =>
		[
			new ApplicationCommandOptionProperties(ApplicationCommandOptionType.Integer, ImageCommandNames.Slice,
				Resources.GetResource(_ => ImageResources.Body_Option_Slice, culture))
			{
				MinValue = 1, MaxValue = 8
			}
		],
		ImageCommandKind.Memeify =>
		[
			new ApplicationCommandOptionProperties(ApplicationCommandOptionType.String, ImageCommandNames.Text,
				Resources.GetResource(_ => ImageResources.Body_Option_Text, culture))
			{
				Required = true, MaxLength = 20
			},
			new ApplicationCommandOptionProperties(ApplicationCommandOptionType.Integer,
				Resources.GetResource(_ => ImageResources.Header_Option_Grid, culture),
				Resources.GetResource(_ => ImageResources.Body_Option_Grid, culture))
			{
				MinValue = 2, MaxValue = 4
			}
		],
		ImageCommandKind.Squoosh or ImageCommandKind.Squooshing => SquooshOptions(culture),
		_ => []
	};

	private static IEnumerable<ApplicationCommandOptionProperties> SquooshOptions(string? culture) =>
	[
		new ApplicationCommandOptionProperties(ApplicationCommandOptionType.Integer, ImageCommandNames.Scale,
			Resources.GetResource(_ => ImageResources.Body_Option_Scale, culture))
		{
			MinValue = 1, MaxValue = 100
		},
		new ApplicationCommandOptionProperties(ApplicationCommandOptionType.Integer, ImageCommandNames.Strength,
			Resources.GetResource(_ => ImageResources.Body_Option_Strength, culture))
		{
			MinValue = 1, MaxValue = 10
		}
	];
}
