using System.Globalization;
using Demolite.Discord.Images.Models;

namespace Demolite.Discord.Images.Effects;

public static class MemeText
{
	/// <summary>
	/// Splits the text into two halves. With an odd number of letters, the middle letter goes to the second half.
	/// </summary>
	public static (string First, string Second) Split(string text)
	{
		var letters = LettersOf(text);
		var middle = letters.Length / 2;

		return (string.Concat(letters[..middle]), string.Concat(letters[middle..]));
	}

	/// <summary>
	/// Returns the caption of the panel. Mirrored halves show their text reversed.
	/// </summary>
	public static string CaptionOf(MemePanel panel, string text)
	{
		var halves = Split(text);
		return TextOf(panel.Left, halves) + TextOf(panel.Right, halves);
	}

	private static string TextOf(MemeHalf half, (string First, string Second) halves) => half switch
	{
		MemeHalf.Left => halves.First,
		MemeHalf.Right => halves.Second,
		MemeHalf.MirroredLeft => Reversed(halves.First),
		_ => Reversed(halves.Second)
	};

	private static string Reversed(string text) => string.Concat(LettersOf(text).Reverse());

	/// <summary>
	/// Returns the visible letters of the text, keeping combined characters together.
	/// </summary>
	private static string[] LettersOf(string text)
	{
		var enumerator = StringInfo.GetTextElementEnumerator(text);
		var letters = new List<string>();

		while (enumerator.MoveNext())
			letters.Add(enumerator.GetTextElement());

		return [..letters];
	}
}
