namespace SuitUpMobile.Controls;

/// <summary>
/// Draws the amber fit-score ring from the prototype: a light track circle
/// with an amber arc for the percentage and the number in the middle.
/// </summary>
public class FitRingDrawable : IDrawable
{
	public int Percent { get; set; }
	public Color TrackColor { get; set; } = Color.FromArgb("#E8E4DA");
	public Color ArcColor { get; set; } = Color.FromArgb("#F5A301");
	public Color TextColor { get; set; } = Color.FromArgb("#0B1B3A");
	public float StrokeSize { get; set; } = 7f;

	public void Draw(ICanvas canvas, RectF dirtyRect)
	{
		float size = Math.Min(dirtyRect.Width, dirtyRect.Height);
		float cx = dirtyRect.Width / 2f;
		float cy = dirtyRect.Height / 2f;
		float r = (size - StrokeSize) / 2f;
		var bounds = new RectF(cx - r, cy - r, r * 2, r * 2);

		canvas.StrokeColor = TrackColor;
		canvas.StrokeSize = StrokeSize;
		canvas.DrawEllipse(bounds);

		float sweep = Math.Clamp(Percent, 0, 100) * 3.6f;
		if (sweep > 0)
		{
			// Build the arc from points so it renders the same on every
			// platform: start at the top, sweep clockwise (y axis points
			// down, so positive angles move clockwise on screen).
			var path = new PathF();
			int steps = Math.Max(2, (int)(sweep / 3f));
			for (int i = 0; i <= steps; i++)
			{
				double rad = (-90 + sweep * i / steps) * Math.PI / 180.0;
				float x = cx + r * (float)Math.Cos(rad);
				float y = cy + r * (float)Math.Sin(rad);
				if (i == 0) path.MoveTo(x, y); else path.LineTo(x, y);
			}
			canvas.StrokeColor = ArcColor;
			canvas.StrokeSize = StrokeSize;
			canvas.StrokeLineCap = LineCap.Round;
			canvas.StrokeLineJoin = LineJoin.Round;
			canvas.DrawPath(path);
		}

		canvas.FontColor = TextColor;
		canvas.FontSize = size * 0.26f;
		canvas.Font = Microsoft.Maui.Graphics.Font.DefaultBold;
		canvas.DrawString($"{Percent}%",
			new RectF(0, cy - size * 0.16f, dirtyRect.Width, size * 0.32f),
			HorizontalAlignment.Center, VerticalAlignment.Center);
	}
}

/// <summary>Drop-in ring: &lt;controls:FitRing Percent="78" WidthRequest="64" HeightRequest="64" /&gt;</summary>
public class FitRing : GraphicsView
{
	public static readonly BindableProperty PercentProperty =
		BindableProperty.Create(nameof(Percent), typeof(int), typeof(FitRing), 0,
			propertyChanged: (b, _, _) => ((FitRing)b).Refresh());

	public int Percent
	{
		get => (int)GetValue(PercentProperty);
		set => SetValue(PercentProperty, value);
	}

	private readonly FitRingDrawable _drawable = new();

	public FitRing()
	{
		Drawable = _drawable;
		WidthRequest = 64;
		HeightRequest = 64;
	}

	private void Refresh()
	{
		_drawable.Percent = Percent;
		Invalidate();
	}
}
