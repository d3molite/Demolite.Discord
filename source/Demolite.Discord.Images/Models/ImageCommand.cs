namespace Demolite.Discord.Images.Models;

public sealed record ImageCommand(ImageCommandKind Kind)
{
	public double Factor { get; init; } = 1;

	public int Slice { get; init; } = 1;

	public string Text { get; init; } = string.Empty;

	public int Grid { get; init; } = 3;

	public int Scale { get; init; } = 25;

	public int Strength { get; init; } = 2;
}
