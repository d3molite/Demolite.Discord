namespace Demolite.Discord.Reactions.Tests;

/// <summary>
/// A random source that returns the queued values in order, then always 0.
/// </summary>
public sealed class QueuedRandom(params int[] values) : Random
{
	private readonly Queue<int> _values = new(values);

	public List<int> RequestedMaxValues { get; } = [];

	/// <summary>
	/// Returns the next queued value and remembers the requested upper bound.
	/// </summary>
	public override int Next(int maxValue)
	{
		RequestedMaxValues.Add(maxValue);
		return _values.Count > 0 ? _values.Dequeue() : 0;
	}
}
