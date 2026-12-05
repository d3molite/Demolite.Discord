using Demolite.Discord.Core.Extensions;
using Demolite.Discord.Logging.Interfaces;
using Demolite.Discord.Logging.Resources;
using NetCord.Rest;

namespace Demolite.Discord.Logging.Services;

public sealed class LogMessageBuilder(TimeProvider timeProvider) : ILogMessageBuilder
{
	private const int FieldValueLimit = 1024;
	private const int FieldCountLimit = 25;
	private const int EmbedTextLimit = 6000;

	/// <summary>
	/// Turns a log embed into the messages to post, split where one message is not enough.
	/// </summary>
	public IReadOnlyList<MessageProperties> Build(EmbedProperties embed, string? culture)
	{
		var title = CreateTitle();
		var fields = SplitLongFields(ReplaceEmptyValues(embed.Fields ?? [], culture));

		return GroupForEmbeds(fields, title.Length + (embed.Description?.Length ?? 0))
			.Select(group => CreateMessage(embed, title, group))
			.ToList();
	}

	private string CreateTitle() => $"Log - {timeProvider.GetUtcNow():HH:mm:ss} (UTC)";

	private static IEnumerable<EmbedFieldProperties> ReplaceEmptyValues(
		IEnumerable<EmbedFieldProperties> fields, string? culture)
	{
		var noText = LoggingResource.ResourceManager.GetResource(_ => LoggingResource.Body_NoText, culture);

		return fields.Select(field => string.IsNullOrWhiteSpace(field.Value) ? CopyField(field, noText) : field);
	}

	private static IEnumerable<EmbedFieldProperties> SplitLongFields(IEnumerable<EmbedFieldProperties> fields)
		=> fields.SelectMany(field => field.Value!.Chunk(FieldValueLimit)
			.Select(chunk => CopyField(field, new string(chunk))));

	/// <summary>
	/// Groups the fields so that each group fits into one embed next to the given fixed text length.
	/// Always returns at least one group.
	/// </summary>
	private static IEnumerable<List<EmbedFieldProperties>> GroupForEmbeds(
		IEnumerable<EmbedFieldProperties> fields, int fixedTextLength)
	{
		var group = new List<EmbedFieldProperties>();
		var textLength = fixedTextLength;

		foreach (var field in fields)
		{
			var fieldLength = TextLength(field);

			if (group.Count > 0 && (group.Count == FieldCountLimit || textLength + fieldLength > EmbedTextLimit))
			{
				yield return group;
				group = [];
				textLength = fixedTextLength;
			}

			group.Add(field);
			textLength += fieldLength;
		}

		yield return group;
	}

	private static int TextLength(EmbedFieldProperties field) => (field.Name?.Length ?? 0) + (field.Value?.Length ?? 0);

	private static EmbedFieldProperties CopyField(EmbedFieldProperties field, string value)
		=> new() { Name = field.Name, Value = value, Inline = field.Inline };

	private static MessageProperties CreateMessage(EmbedProperties source, string title, List<EmbedFieldProperties> fields)
		=> new()
		{
			Content = string.Empty,
			Embeds =
			[
				new EmbedProperties
				{
					Title = title,
					Description = source.Description,
					Color = source.Color,
					Fields = fields
				}
			]
		};
}
