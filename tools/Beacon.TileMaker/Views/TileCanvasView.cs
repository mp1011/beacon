namespace Beacon.TileMaker.Views;

/// <summary>Shows a <see cref="TileCanvas"/> enlarged. The left button draws with the pen and the right button picks a color.</summary>
public sealed class TileCanvasView : Control
{
    /// <summary>The smallest enlargement at which lines between the pixels leave the picture readable.</summary>
    private const int SmallestGridScale = 5;

    private readonly DrawStroke drawStroke;
    private readonly PickColor pickColor;
    private TileCanvas? canvas;

    /// <summary>The last pixel of the stroke being drawn; null when the left button is up.</summary>
    private Point? strokeEnd;

    /// <summary>Raised when the user has drawn.</summary>
    public event EventHandler? Drawn;

    /// <summary>Raised when the user picks a color.</summary>
    public event EventHandler? PenChanged;

    public TileCanvasView(DrawStroke drawStroke, PickColor pickColor)
    {
        this.drawStroke = drawStroke;
        this.pickColor = pickColor;
        Dock = DockStyle.Fill;
        DoubleBuffered = true;
        ResizeRedraw = true;
        BackColor = SystemColors.AppWorkspace;
    }

    private PreviewLayout? Fitted =>
        canvas == null ? null : PreviewLayout.Fit(client: ClientSize, image: canvas.Image.Size, repeats: 1);

    public void ShowCanvas(TileCanvas? shown)
    {
        canvas = shown;
        strokeEnd = null;
        ShowPen();
        Invalidate();
    }

    /// <summary>Makes the cursor a pen once a color is chosen.</summary>
    public void ShowPen() => Cursor = canvas?.Pen == null ? Cursors.Default : PenCursor.Instance;

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (canvas == null || Fitted is not { } layout) return;
        var pixel = layout.PixelAt(e.Location);
        if (e.Button == MouseButtons.Left) Draw(target: canvas, from: pixel, to: pixel);
        else if (e.Button == MouseButtons.Right && pickColor.Execute(canvas, pixel))
        {
            ShowPen();
            PenChanged?.Invoke(sender: this, e: EventArgs.Empty);
        }
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        if (canvas == null || strokeEnd is not { } from || Fitted is not { } layout) return;
        var pixel = layout.PixelAt(e.Location);
        if (pixel != from) Draw(target: canvas, from, to: pixel);
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        if (e.Button == MouseButtons.Left) strokeEnd = null;
    }

    protected override void OnMouseCaptureChanged(EventArgs e)
    {
        base.OnMouseCaptureChanged(e);
        strokeEnd = null;
    }

    private void Draw(TileCanvas target, Point from, Point to)
    {
        if (!drawStroke.Execute(canvas: target, from, to)) return;
        strokeEnd = to;
        Invalidate();
        Drawn?.Invoke(sender: this, e: EventArgs.Empty);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (canvas == null || Fitted is not { First: var area }) return;
        e.Graphics.InterpolationMode = InterpolationMode.NearestNeighbor;
        e.Graphics.PixelOffsetMode = PixelOffsetMode.Half;
        e.Graphics.DrawImage(image: canvas.Image, rect: area);
        var scale = area.Width / canvas.Image.Width;
        if (scale < SmallestGridScale) return;
        using var grid = new Pen(Color.FromArgb(alpha: 70, baseColor: Color.Gray));
        for (var x = area.Left; x <= area.Right; x += scale)
            e.Graphics.DrawLine(pen: grid, x1: x, y1: area.Top, x2: x, y2: area.Bottom);
        for (var y = area.Top; y <= area.Bottom; y += scale)
            e.Graphics.DrawLine(pen: grid, x1: area.Left, y1: y, x2: area.Right, y2: y);
    }
}
