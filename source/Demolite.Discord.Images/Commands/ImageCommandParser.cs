using System.Globalization;
using Demolite.Discord.Images.Models;

namespace Demolite.Discord.Images.Commands;

public static class ImageCommandParser
{
	/// <summary>
	/// Creates the image command from the slash command name and its options. Returns false for other commands.
	/// Missing options keep their defaults.
	/// </summary>
	public static bool TryParse(string name, IReadOnlyDictionary<string, string> options, out ImageCommand command)
	{
		var kind = ImageCommandNames.ByKind.FirstOrDefault(entry => entry.Value == name);
		command = new ImageCommand(kind.Key);

		if (kind.Value is null)
			return false;

		command = command with
		{
			Factor = ReadDouble(options, ImageCommandNames.Factor) ?? command.Factor,
			Slice = ReadInt(options, ImageCommandNames.Slice) ?? command.Slice,
			Text = options.GetValueOrDefault(ImageCommandNames.Text, command.Text),
			Grid = ReadInt(options, ImageCommandNames.Grid) ?? ReadInt(options, ImageCommandNames.GridGerman) ?? command.Grid,
			Scale = ReadInt(options, ImageCommandNames.Scale) ?? command.Scale,
			Strength = ReadInt(options, ImageCommandNames.Strength) ?? command.Strength
		};
		return true;
	}

	private static double? ReadDouble(IReadOnlyDictionary<string, string> options, string name)
		=> options.TryGetValue(name, out var value) && double.TryParse(value, CultureInfo.InvariantCulture, out var number)
			? number
			: null;

	private static int? ReadInt(IReadOnlyDictionary<string, string> options, string name)
		=> options.TryGetValue(name, out var value) && int.TryParse(value, CultureInfo.InvariantCulture, out var number)
			? number
			: null;
}
