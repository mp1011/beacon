namespace Beacon.WorldMapEditor.Views;

/// <summary>The grid of tiles that Tiles mode draws with; clicking one selects it.</summary>
public sealed class TilePalettePanel : Panel
{
    private readonly EditorState _state;
    private readonly DrawTilePalette _draw;

    /// <summary>Raised when the draw target or the layer visibility changes, so the map can redraw.</summary>
    public event EventHandler? Edited;

    public TilePalettePanel(
        EditorState state,
         DrawTilePalette draw,
        PickPaletteTile pick,
        LayerControls layers
    )
    {
        _state = state;
        _draw = draw;
        DoubleBuffered = true;
        Dock = DockStyle.Right;
        // As wide as the settings it replaces, so switching modes does not resize the map.
        Width = 310;

        layers.Edited += (_, _) => Edited?.Invoke(sender: this, e: EventArgs.Empty);
        Controls.Add(layers);

        var grid = new Panel { Location = new Point(x: 6, y: 66) };
        if (state.TileSheet is { } sheet)
        {
            var rows = (sheet.Types.Keys.DefaultIfEmpty().Max() + sheet.Columns - 1) / sheet.Columns;
            grid.Size = new Size(
                width: sheet.Columns * DrawTilePalette.CellSize,
                height: rows * DrawTilePalette.CellSize
            );
        }

        var typeLabel = new Label
        {
            AutoSize = true,
            Location = new Point(x: grid.Left, y: grid.Bottom + 6),
            Text = state.SelectedTileLabel,
        };

        grid.Paint += (_, e) => _draw.Execute(e.Graphics, _state);
        grid.MouseDown += (_, e) =>
        {
            if (e.Button == MouseButtons.Left && pick.Execute(_state, point: e.Location))
            {
                grid.Invalidate();
                typeLabel.Text = _state.SelectedTileLabel;
            }
        };
        AutoScroll = true;
        Controls.Add(grid);
        Controls.Add(typeLabel);
    }
}
