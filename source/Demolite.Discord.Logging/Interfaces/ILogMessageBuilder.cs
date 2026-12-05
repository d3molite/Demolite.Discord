using NetCord.Rest;

namespace Demolite.Discord.Logging.Interfaces;

public interface ILogMessageBuilder
{
	/// <summary>
	/// Turns a log embed into the messages to post, split where one message is not enough.
	/// </summary>
	IReadOnlyList<MessageProperties> Build(EmbedProperties embed, string? culture);
}
