using Demolite.Discord.Logging.Services;
using Microsoft.Extensions.Time.Testing;
using NetCord.Rest;

namespace Demolite.Discord.Logging.Tests.Services;

[TestClass]
public class LogMessageBuilderTests
{
	private const int FieldValueLimit = 1024;
	private const int FieldCountLimit = 25;
	private const int EmbedTextLimit = 6000;

	private static readonly DateTimeOffset UtcNow = new(2026, 12, 5, 13, 45, 10, TimeSpan.Zero);

	private LogMessageBuilder _builder = null!;

	[TestInitialize]
	public void Initialize()
	{
		var timeProvider = new FakeTimeProvider(UtcNow);
		timeProvider.SetLocalTimeZone(
			TimeZoneInfo.CreateCustomTimeZone("UTC+2", TimeSpan.FromHours(2), "UTC+2", "UTC+2"));

		_builder = new LogMessageBuilder(timeProvider);
	}

	[TestMethod]
	public void Build_AnyEmbed_TitleShowsUtcTime()
	{
		var embed = CreateEmbed(Field("Header", "Value"));

		var messages = _builder.Build(embed, null);

		Assert.AreEqual("Log - 13:45:10 (UTC)", SingleEmbed(messages).Title);
	}

	[TestMethod]
	public void Build_SmallEmbed_ReturnsOneMessage()
	{
		var embed = CreateEmbed(Field("Header", "Value"));

		var messages = _builder.Build(embed, null);

		Assert.HasCount(1, messages);
	}

	[TestMethod]
	public void Build_FieldWithEmptyValue_ShowsNoText()
	{
		var embed = CreateEmbed(Field("Content", string.Empty));

		var messages = _builder.Build(embed, null);

		Assert.AreEqual("no text", Fields(SingleEmbed(messages)).Single().Value);
	}

	[TestMethod]
	public void Build_FieldWithEmptyValueAndGermanCulture_ShowsGermanNoText()
	{
		var embed = CreateEmbed(Field("Inhalt", string.Empty));

		var messages = _builder.Build(embed, "de");

		Assert.AreEqual("kein Text", Fields(SingleEmbed(messages)).Single().Value);
	}

	[TestMethod]
	public void Build_FieldLongerThanFieldLimit_SplitsIntoFieldsWithSameHeading()
	{
		var value = new string('a', FieldValueLimit * 2 + 100);
		var embed = CreateEmbed(Field("Content", value));

		var fields = Fields(SingleEmbed(_builder.Build(embed, null)));

		Assert.HasCount(3, fields);
		Assert.IsTrue(fields.All(field => field.Name == "Content"));
		Assert.IsTrue(fields.All(field => field.Value!.Length <= FieldValueLimit));
		Assert.AreEqual(value, string.Concat(fields.Select(field => field.Value)));
	}

	[TestMethod]
	public void Build_MoreFieldsThanMessageLimit_SplitsAcrossMessagesInOrder()
	{
		var fields = Enumerable.Range(1, FieldCountLimit + 5).Select(i => Field($"Header {i}", $"Value {i}")).ToArray();
		var embed = CreateEmbed(fields);

		var messages = _builder.Build(embed, null);

		Assert.HasCount(2, messages);
		Assert.HasCount(FieldCountLimit, Fields(Embed(messages[0])));
		Assert.HasCount(5, Fields(Embed(messages[1])));
		CollectionAssert.AreEqual(
			fields.Select(field => field.Name).ToList(),
			messages.SelectMany(message => Fields(Embed(message))).Select(field => field.Name).ToList());
	}

	[TestMethod]
	public void Build_MoreTextThanMessageLimit_SplitsAcrossMessagesWithinLimit()
	{
		var fields = Enumerable.Range(1, 8).Select(i => Field($"Header {i}", new string('a', 1000))).ToArray();
		var embed = CreateEmbed(fields);

		var messages = _builder.Build(embed, null);

		Assert.IsGreaterThan(1, messages.Count);
		Assert.IsTrue(messages.All(message => TextLength(Embed(message)) <= EmbedTextLimit));
		Assert.IsTrue(messages.All(message => Embed(message).Title == "Log - 13:45:10 (UTC)"));
		Assert.AreEqual(8, messages.Sum(message => Fields(Embed(message)).Count));
	}

	private static EmbedProperties CreateEmbed(params EmbedFieldProperties[] fields) => new() { Fields = fields };

	private static EmbedFieldProperties Field(string name, string value) => new() { Name = name, Value = value };

	private static EmbedProperties SingleEmbed(IReadOnlyList<MessageProperties> messages) => Embed(messages.Single());

	private static EmbedProperties Embed(MessageProperties message) => message.Embeds!.Single();

	private static List<EmbedFieldProperties> Fields(EmbedProperties embed) => embed.Fields!.ToList();

	private static int TextLength(EmbedProperties embed)
		=> (embed.Title?.Length ?? 0)
		   + (embed.Description?.Length ?? 0)
		   + Fields(embed).Sum(field => (field.Name?.Length ?? 0) + (field.Value?.Length ?? 0));
}
