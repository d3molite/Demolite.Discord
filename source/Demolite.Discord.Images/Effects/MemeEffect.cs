using Demolite.Discord.Images.Interfaces;
using Demolite.Discord.Images.Models;
using ImageMagick;

namespace Demolite.Discord.Images.Effects;

public sealed class MemeEffect(IMemeLayout layout) : IMemeEffect
{
	private const uint MaxGridWidth = 2000;
	private const uint Border = 10;
	private const double CaptionBarRatio = 0.2;
	private const double CaptionTextRatio = 0.8;
	private const double CaptionWidthRatio = 0.9;

	private static readonly string FontPath = Path.Combine(AppContext.BaseDirectory, "Fonts", "BebasNeue-Regular.ttf");

	/// <summary>
	/// Replaces every frame with a grid of captioned panels. All frames use the same panels and keep their display time.
	/// Each image has a white border. The grid is at most 2000 pixels wide.
	/// </summary>
	public void Apply(LoadedImage image, string text, int grid)
	{
		var panels = layout.PanelsFor(grid);
		var panelWidth = PanelWidthOf(image.Frames[0].Width, grid);
		var captionBars = panels.Select(panel => CreateCaptionBar(MemeText.CaptionOf(panel, text), panelWidth)).ToList();

		try
		{
			var grids = image.Frames.Select(frame => CreateGrid(frame, panels, captionBars, panelWidth, grid)).ToList();
			ReplaceFrames(image.Frames, grids);
		}
		finally
		{
			captionBars.ForEach(bar => bar.Dispose());
		}
	}

	/// <summary>
	/// Returns the even panel image width, so the grid with all borders fits into the maximum width.
	/// </summary>
	private static uint PanelWidthOf(uint imageWidth, int grid)
		=> Math.Max(2, Math.Min(imageWidth, MaxGridWidth / (uint)grid - 2 * Border) / 2 * 2);

	/// <summary>
	/// Builds the grid for one frame. Each cell shows two image halves inside a white border, with the caption bar below.
	/// </summary>
	private static MagickImage CreateGrid(
		IMagickImage<byte> frame,
		IReadOnlyList<MemePanel> panels,
		IReadOnlyList<IMagickImage<byte>> captionBars,
		uint panelWidth,
		int grid)
	{
		using var halves = new FrameHalves(frame, panelWidth);
		var cellWidth = panelWidth + 2 * Border;
		var cellHeight = halves.Height + 2 * Border + captionBars[0].Height;
		var canvas = new MagickImage(MagickColors.White, cellWidth * (uint)grid, cellHeight * (uint)grid)
		{
			AnimationDelay = frame.AnimationDelay,
			AnimationTicksPerSecond = frame.AnimationTicksPerSecond
		};

		for (var index = 0; index < panels.Count; index++)
		{
			var x = (int)(index % grid * cellWidth + Border);
			var y = (int)(index / grid * cellHeight + Border);

			canvas.Composite(halves.Of(panels[index].Left), x, y, CompositeOperator.Copy);
			canvas.Composite(halves.Of(panels[index].Right), x + (int)panelWidth / 2, y, CompositeOperator.Copy);
			canvas.Composite(captionBars[index], x, y + (int)(halves.Height + Border), CompositeOperator.Copy);
		}

		return canvas;
	}

	/// <summary>
	/// Creates a white bar with the caption in black, centered. A caption wider than the panel is scaled down until it fits.
	/// </summary>
	private static MagickImage CreateCaptionBar(string caption, uint panelWidth)
	{
		var height = Math.Max(1, (uint)Math.Round(panelWidth * CaptionBarRatio));
		var maxTextWidth = Math.Max(1, (uint)(panelWidth * CaptionWidthRatio));
		var bar = new MagickImage(MagickColors.White, panelWidth, height);

		using var text = RenderText(caption, Math.Max(1, height * CaptionTextRatio));

		if (text.Width > maxTextWidth)
			text.Resize(new MagickGeometry(maxTextWidth, 0));

		bar.Composite(text, Gravity.Center, CompositeOperator.Over);
		return bar;
	}

	/// <summary>
	/// Draws the caption once in black on a transparent image and trims it to the text.
	/// The text is drawn literally. Rendering text is slow, so each caption is drawn only once.
	/// </summary>
	private static MagickImage RenderText(string caption, double fontSize)
	{
		var size = (uint)Math.Ceiling(fontSize * 2);
		var text = new MagickImage(MagickColors.Transparent, size * (uint)(caption.Length + 1), size);

		text.Settings.Font = FontPath;
		text.Settings.FontPointsize = fontSize;
		text.Settings.FillColor = MagickColors.Black;
		text.Annotate(caption, Gravity.Center);
		text.Trim();
		text.ResetPage();

		return text;
	}

	private static void ReplaceFrames(MagickImageCollection frames, IReadOnlyList<MagickImage> replacements)
	{
		var old = frames.ToList();
		frames.Clear();
		old.ForEach(frame => frame.Dispose());

		foreach (var replacement in replacements)
			frames.Add(replacement);
	}

	/// <summary>
	/// The four halves of one frame scaled to the panel width: left, right and both mirrored.
	/// </summary>
	private sealed class FrameHalves : IDisposable
	{
		private readonly Dictionary<MemeHalf, IMagickImage<byte>> _halves;

		public FrameHalves(IMagickImage<byte> frame, uint panelWidth)
		{
			using var scaled = frame.Clone();
			scaled.Resize(new MagickGeometry(panelWidth, 0));
			scaled.Resize(new MagickGeometry(panelWidth, scaled.Height) { IgnoreAspectRatio = true });
			Height = scaled.Height;

			var halfWidth = panelWidth / 2;
			var left = Crop(scaled, 0, halfWidth);
			var right = Crop(scaled, (int)halfWidth, halfWidth);

			_halves = new Dictionary<MemeHalf, IMagickImage<byte>>
			{
				[MemeHalf.Left] = left,
				[MemeHalf.Right] = right,
				[MemeHalf.MirroredLeft] = Flopped(left),
				[MemeHalf.MirroredRight] = Flopped(right)
			};
		}

		public uint Height { get; }

		public IMagickImage<byte> Of(MemeHalf half) => _halves[half];

		/// <summary>
		/// Releases all halves.
		/// </summary>
		public void Dispose()
		{
			foreach (var half in _halves.Values)
				half.Dispose();
		}

		private static IMagickImage<byte> Crop(IMagickImage<byte> image, int x, uint width)
		{
			var half = image.Clone();
			half.Crop(new MagickGeometry(x, 0, width, image.Height));
			half.ResetPage();
			return half;
		}

		private static IMagickImage<byte> Flopped(IMagickImage<byte> half)
		{
			var flopped = half.Clone();
			flopped.Flop();
			return flopped;
		}
	}
}
