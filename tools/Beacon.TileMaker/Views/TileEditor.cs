namespace Beacon.TileMaker.Views;

/// <summary>The left side of the window: the palette and Clear, above the tile being edited and its repeated preview.</summary>
public sealed class TileEditor : UserControl
{
    private readonly PatternPreview repeated = new(repeats: 3);

    public PaletteBar Palette { get; } = new();

    public TileCanvasView View { get; }

    public Control RepeatedPreview => repeated;

    public Button ClearButton { get; } = new() { Text = "Clear", AutoSize = true, Enabled = false };

    /// <summary>What is being edited; null when the left side is empty.</summary>
    public TileCanvas? Canvas { get; private set; }

    /// <summary>Raised when another canvas, or none, is shown.</summary>
    public event EventHandler? CanvasChanged;

    public TileEditor(DrawStroke drawStroke, PickColor pickColor)
    {
        View = new TileCanvasView(drawStroke, pickColor);
        Dock = DockStyle.Fill;
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, height: 60));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, height: 100));
        var top = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Margin = Padding.Empty };
        top.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, width: 100));
        top.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        top.Controls.Add(Palette);
        top.Controls.Add(ClearButton);
        var previews = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Margin = Padding.Empty };
        previews.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, width: 50));
        previews.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, width: 50));
        previews.Controls.Add(View);
        previews.Controls.Add(repeated);
        layout.Controls.Add(top);
        layout.Controls.Add(previews);
        Controls.Add(layout);

        Palette.PenChanged += (_, _) => View.ShowPen();
        View.PenChanged += (_, _) => Palette.Invalidate();
        View.Drawn += (_, _) => repeated.Invalidate();
        ClearButton.Click += (_, _) => ShowCanvas(null);
    }

    /// <summary>Shows a canvas, or nothing, and disposes the one shown before.</summary>
    public void ShowCanvas(TileCanvas? shown)
    {
        var previous = Canvas;
        Canvas = shown;
        Palette.ShowCanvas(shown);
        View.ShowCanvas(shown);
        repeated.Pattern = shown?.Image;
        repeated.Invalidate();
        ClearButton.Enabled = shown != null;
        if (previous != shown) previous?.Dispose();
        CanvasChanged?.Invoke(sender: this, e: EventArgs.Empty);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) Canvas?.Dispose();
        base.Dispose(disposing);
    }
}
