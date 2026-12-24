namespace Beacon.TileMaker.Views;

/// <summary>The colors of a <see cref="TileCanvas"/> as swatches; clicking one makes it the pen.</summary>
public sealed class PaletteBar : Control
{
    private const int LargestSwatch = 26;
    private const int SmallestSwatch = 6;

    private TileCanvas? canvas;

    /// <summary>Raised when the user chooses a color.</summary>
    public event EventHandler? PenChanged;

    public PaletteBar()
    {
        Dock = DockStyle.Fill;
        DoubleBuffered = true;
        ResizeRedraw = true;
    }

    public void ShowCanvas(TileCanvas? shown)
    {
        canvas = shown;
        Invalidate();
    }

    /// <summary>Where the swatch of a palette color is drawn. Swatches shrink so that a long palette fits.</summary>
    public Rectangle SwatchBounds(int index)
    {
        var count = canvas?.Palette.Count ?? 0;
        var size = LargestSwatch;
        while (size > SmallestSwatch && (ClientSize.Width / size) * (ClientSize.Height / size) < count) size--;
        var perRow = Math.Max(val1: 1, val2: ClientSize.Width / size);
        return new Rectangle(x: index % perRow * size, y: index / perRow * size, width: size, height: size);
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (canvas == null || e.Button != MouseButtons.Left) return;
        for (var index = 0; index < canvas.Palette.Count; index++)
        {
            if (!SwatchBounds(index).Contains(e.Location)) continue;
            canvas.Pen = canvas.Palette[index];
            Invalidate();
            PenChanged?.Invoke(sender: this, e: EventArgs.Empty);
            return;
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (canvas == null) return;
        for (var index = 0; index < canvas.Palette.Count; index++)
            DrawSwatch(e.Graphics, color: canvas.Palette[index], bounds: SwatchBounds(index));
    }

    private void DrawSwatch(Graphics graphics, Color color, Rectangle bounds)
    {
        var box = new Rectangle(x: bounds.X + 1, y: bounds.Y + 1, width: bounds.Width - 3, height: bounds.Height - 3);
        using var fill = new SolidBrush(color.A == 0 ? Color.White : color);
        graphics.FillRectangle(brush: fill, rect: box);
        if (color.A == 0) graphics.DrawLine(pen: Pens.Red, x1: box.Left, y1: box.Bottom, x2: box.Right, y2: box.Top);
        graphics.DrawRectangle(pen: Pens.Black, rect: box);
        if (canvas?.Pen != color) return;
        // A light line inside a dark one, to stand out on any color.
        box.Inflate(width: -1, height: -1);
        graphics.DrawRectangle(pen: Pens.White, rect: box);
        box.Inflate(width: -1, height: -1);
        graphics.DrawRectangle(pen: Pens.Black, rect: box);
    }
}
