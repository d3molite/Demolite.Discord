using NetCord.JsonModels;
using NetCord.Rest;

namespace Demolite.Discord.Logging.Extensions;

public static class EmbedExtensions
{
	/// <summary>
	/// Creates a log embed from the fields. Title and splitting are added when the log messages are built.
	/// </summary>
	public static EmbedProperties CreateLogEmbed(this JsonEmbedField[] fields)
		=> new() { Fields = fields.Select(field => field.CreateEmbedField()).ToArray() };

	private static EmbedFieldProperties CreateEmbedField(this JsonEmbedField field)
		=> new() { Name = field.Name, Value = field.Value, Inline = field.Inline };
}
