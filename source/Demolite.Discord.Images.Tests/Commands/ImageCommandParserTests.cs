using Demolite.Discord.Images.Commands;
using Demolite.Discord.Images.Models;

namespace Demolite.Discord.Images.Tests.Commands;

[TestClass]
public class ImageCommandParserTests
{
	[TestMethod]
	[DataRow("waaw", ImageCommandKind.Waaw)]
	[DataRow("woow", ImageCommandKind.Woow)]
	[DataRow("haah", ImageCommandKind.Haah)]
	[DataRow("hooh", ImageCommandKind.Hooh)]
	[DataRow("reverse", ImageCommandKind.Reverse)]
	[DataRow("gifspeed", ImageCommandKind.GifSpeed)]
	[DataRow("needsmorejpeg", ImageCommandKind.NeedsMoreJpeg)]
	[DataRow("mandala", ImageCommandKind.Mandala)]
	[DataRow("memeify", ImageCommandKind.Memeify)]
	[DataRow("squoosh", ImageCommandKind.Squoosh)]
	[DataRow("squooshing", ImageCommandKind.Squooshing)]
	[DataRow("undo", ImageCommandKind.Undo)]
	public void TryParse_KnownName_ReturnsCommandKind(string name, ImageCommandKind kind)
	{
		var parsed = ImageCommandParser.TryParse(name, new Dictionary<string, string>(), out var command);

		Assert.IsTrue(parsed);
		Assert.AreEqual(kind, command.Kind);
	}

	[TestMethod]
	public void TryParse_UnknownName_ReturnsFalse()
	{
		Assert.IsFalse(ImageCommandParser.TryParse("feedback", new Dictionary<string, string>(), out _));
	}

	[TestMethod]
	public void TryParse_Factor_ReadsDecimalPoint()
	{
		ImageCommandParser.TryParse("gifspeed", new Dictionary<string, string> { ["factor"] = "2.5" }, out var command);

		Assert.AreEqual(2.5, command.Factor);
	}

	[TestMethod]
	public void TryParse_SliceGiven_ReadsSlice()
	{
		ImageCommandParser.TryParse("mandala", new Dictionary<string, string> { ["slice"] = "6" }, out var command);

		Assert.AreEqual(6, command.Slice);
	}

	[TestMethod]
	public void TryParse_NoSlice_UsesSliceOne()
	{
		ImageCommandParser.TryParse("mandala", new Dictionary<string, string>(), out var command);

		Assert.AreEqual(1, command.Slice);
	}

	[TestMethod]
	[DataRow("grid")]
	[DataRow("raster")]
	public void TryParse_GridInAnyLanguage_ReadsGrid(string optionName)
	{
		ImageCommandParser.TryParse(
			"memeify",
			new Dictionary<string, string> { ["text"] = "donald", [optionName] = "4" },
			out var command);

		Assert.AreEqual("donald", command.Text);
		Assert.AreEqual(4, command.Grid);
	}

	[TestMethod]
	public void TryParse_ScaleAndStrengthGiven_ReadsBoth()
	{
		ImageCommandParser.TryParse(
			"squoosh",
			new Dictionary<string, string> { ["scale"] = "80", ["strength"] = "5" },
			out var command);

		Assert.AreEqual(80, command.Scale);
		Assert.AreEqual(5, command.Strength);
	}

	[TestMethod]
	public void TryParse_NoScaleAndStrength_UsesScale25AndStrength2()
	{
		ImageCommandParser.TryParse("squooshing", new Dictionary<string, string>(), out var command);

		Assert.AreEqual(25, command.Scale);
		Assert.AreEqual(2, command.Strength);
	}

	[TestMethod]
	public void TryParse_NoGrid_UsesGridThree()
	{
		ImageCommandParser.TryParse("memeify", new Dictionary<string, string> { ["text"] = "donald" }, out var command);

		Assert.AreEqual(3, command.Grid);
	}
}
