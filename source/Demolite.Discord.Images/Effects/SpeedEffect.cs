using Demolite.Discord.Images.Interfaces;
using Demolite.Discord.Images.Models;
using ImageMagick;

namespace Demolite.Discord.Images.Effects;

public sealed class SpeedEffect : ISpeedEffect
{
	private const double MinDisplayMilliseconds = 20;
	private const double BrowserDisplayMilliseconds = 100;
	private const int TicksPerSecond = 100;

	/// <summary>
	/// Divides the display time of every frame by the factor.
	/// When frames would be shown shorter than 20 ms, neighboring frames are merged into groups.
	/// Only the first frame of a group is kept and shows for the whole group.
	/// </summary>
	public void Apply(LoadedImage image, double factor)
	{
		var displayTimes = image.Frames.Select(DisplayMillisecondsOf).ToArray();
		var groups = GroupFrames(displayTimes, factor);

		for (var index = groups.Count - 1; index >= 0; index--)
		{
			var group = groups[index];

			RemoveFrames(image.Frames, group.Start + 1, group.Length - 1);
			SetDisplayTime(image.Frames[group.Start], DurationOf(displayTimes, group, factor));
		}
	}

	/// <summary>
	/// Returns the display time of the frame in milliseconds. Times below 20 ms count as 100 ms, as browsers play them.
	/// </summary>
	private static double DisplayMillisecondsOf(IMagickImage<byte> frame)
	{
		var ticks = frame.AnimationTicksPerSecond > 0 ? frame.AnimationTicksPerSecond : TicksPerSecond;
		var milliseconds = frame.AnimationDelay * 1000.0 / ticks;
		return milliseconds < MinDisplayMilliseconds ? BrowserDisplayMilliseconds : milliseconds;
	}

	/// <summary>
	/// Finds the smallest group size where every group is shown at least 20 ms after the speed change.
	/// A too short last group is merged into the group before it.
	/// </summary>
	private static List<(int Start, int Length)> GroupFrames(double[] displayTimes, double factor)
	{
		for (var size = 1; size < displayTimes.Length; size++)
		{
			var groups = GroupsOfSize(displayTimes, factor, size);

			if (groups.All(group => DurationOf(displayTimes, group, factor) >= MinDisplayMilliseconds))
				return groups;
		}

		return [(0, displayTimes.Length)];
	}

	private static List<(int Start, int Length)> GroupsOfSize(double[] displayTimes, double factor, int size)
	{
		var groups = Enumerable.Range(0, (displayTimes.Length + size - 1) / size)
			.Select(index => (Start: index * size, Length: Math.Min(size, displayTimes.Length - index * size)))
			.ToList();

		if (groups.Count > 1 && DurationOf(displayTimes, groups[^1], factor) < MinDisplayMilliseconds)
		{
			var last = groups[^1];
			groups.RemoveAt(groups.Count - 1);
			groups[^1] = (groups[^1].Start, groups[^1].Length + last.Length);
		}

		return groups;
	}

	private static double DurationOf(double[] displayTimes, (int Start, int Length) group, double factor)
		=> displayTimes.Skip(group.Start).Take(group.Length).Sum() / factor;

	private static void RemoveFrames(MagickImageCollection frames, int start, int count)
	{
		for (var removed = 0; removed < count; removed++)
		{
			var frame = frames[start];
			frames.RemoveAt(start);
			frame.Dispose();
		}
	}

	/// <summary>
	/// Sets the display time in hundredths of a second, as GIF stores it, and at least 20 ms.
	/// </summary>
	private static void SetDisplayTime(IMagickImage<byte> frame, double milliseconds)
	{
		frame.AnimationTicksPerSecond = TicksPerSecond;
		frame.AnimationDelay = (uint)Math.Max(MinDisplayMilliseconds / 10, Math.Round(milliseconds / 10));
	}
}
