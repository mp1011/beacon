namespace Beacon.TileMaker.Views;

/// <summary>Draws a <see cref="TilesetSheet"/> as a grid and lets the user click a cell to select it. A slanted selected tile
/// has its line drawn over it.</summary>
public sealed class TilesetPanel : Control
{
    public static readonly Color LineColor = Color.Cyan;

    private TilesetSheet? sheet;

    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public TilesetSheet? Sheet
    {
        get => sheet;
        set { sheet = value; Invalidate(); SelectionChanged?.Invoke(sender: this, e: EventArgs.Empty); }
    }

    public event EventHandler? SelectionChanged;

    public TilesetPanel()
    {
        Dock = DockStyle.Fill;
        DoubleBuffered = true;
        ResizeRedraw = true;
        BackColor = SystemColors.AppWorkspace;
    }

    private (int Scale, int Left, int Top) LayoutTileset()
    {
        var image = sheet!.Image;
        var scale = Math.Max(val1: 1, val2: Math.Min(ClientSize.Width / image.Width, ClientSize.Height / image.Height));
        return (scale, Left: 0, Top: 0);
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (sheet == null) return;
        var (scale, left, top) = LayoutTileset();
        if (sheet.SelectAt(pixelX: (e.X - left) / scale, pixelY: (e.Y - top) / scale))
        {
            Invalidate();
            SelectionChanged?.Invoke(sender: this, e: EventArgs.Empty);
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (sheet == null) return;
        var image = sheet.Image;
        var (scale, left, top) = LayoutTileset();
        var cell = TilesetSheet.CellSize * scale;
        var bounds = new Rectangle(x: left, y: top, width: image.Width * scale, height: image.Height * scale);
        e.Graphics.FillRectangle(Brushes.Black, rect: bounds);
        e.Graphics.InterpolationMode = InterpolationMode.NearestNeighbor;
        e.Graphics.PixelOffsetMode = PixelOffsetMode.Half;
        e.Graphics.DrawImage(image, rect: bounds);
        using var grid = new Pen(Color.FromArgb(alpha: 90, baseColor: Color.White));
        for (var x = 0; x <= sheet.TilesX; x++)
            e.Graphics.DrawLine(pen: grid, x1: left + x * cell, y1: top, x2: left + x * cell, y2: top + bounds.Height);
        for (var y = 0; y <= sheet.TilesY; y++)
            e.Graphics.DrawLine(pen: grid, x1: left, y1: top + y * cell, x2: left + bounds.Width, y2: top + y * cell);
        if (sheet.Selected is not { } selected) return;
        using var border = new Pen(color: Color.Yellow, width: 2);
        e.Graphics.DrawRectangle(
            pen: border,
            x: left + selected.X * cell + 1,
            y: top + selected.Y * cell + 1,
            width: cell - 2,
            height: cell - 2
        );
        if (sheet.SlantAt(selected.X, selected.Y) is not { } slant) return;
        using var line = new Pen(LineColor, width: 2);
        e.Graphics.DrawLine(
            pen: line,
            x1: left + selected.X * cell,
            y1: top + (float)((selected.Y + 1 - slant.LeftY) * cell),
            x2: left + (selected.X + 1) * cell,
            y2: top + (float)((selected.Y + 1 - slant.RightY) * cell)
        );
    }
}
