namespace Beacon.WorldMapEditor.Views;

/// <summary>
/// Tiles mode's right panel: the layer controls, then each tile set of the selected region stacked, with its name, a
/// Remove button and its grid of tiles (clicking one selects it), then Add Tile Set. The panel scrolls.
/// </summary>
[ExceedsDependencyLimit("The grid, picking, and adding and removing a set are each their own Command.")]
public sealed class TilePalettePanel : Panel
{
    private const int Gap = 6;

    private readonly EditorState _state;
    private readonly DrawTilePalette _draw;
    private readonly PickPaletteTile _pick;
    private readonly ListAddableTileSets _listAddable;
    private readonly AddTileSet _add;
    private readonly RemoveTileSet _remove;
    private readonly LayerControls _layers;
    private readonly List<Control> _sets = [];
    private readonly Label _typeLabel = new() { AutoSize = true };
    private string _shown = "";

    /// <summary>Raised when the layer visibility or the region's tile sets change, so the map can redraw.</summary>
    public event EventHandler? Edited;

    public TilePalettePanel(
        EditorState state,
        DrawTilePalette draw,
        PickPaletteTile pick,
        LayerControls layers,
        ListAddableTileSets listAddable,
        AddTileSet add,
        RemoveTileSet remove
    )
    {
        _layers = layers;
        _state = state;
        _draw = draw;
        _pick = pick;
        _listAddable = listAddable;
        _add = add;
        _remove = remove;
        DoubleBuffered = true;
        Dock = DockStyle.Right;
        // As wide as the settings it replaces, so switching modes does not resize the map.
        Width = 310;
        AutoScroll = true;

        layers.Edited += (_, _) => Edited?.Invoke(sender: this, e: EventArgs.Empty);
        Controls.Add(layers);
        Controls.Add(_typeLabel);
        Rebuild();
    }

    /// <summary>Refreshes the hint about selecting a region to draw in and the region's tile sets.</summary>
    public void ShowSelection()
    {
        _layers.ShowHint();
        var region = _state.ActiveRegion;
        var signature = Signature(region);
        if (signature != _shown)
        {
            Rebuild();
        }

        // The selection may have moved to another set with the region.
        foreach (var grid in _sets.OfType<Panel>())
        {
            grid.Invalidate();
        }

        _typeLabel.Text = _state.SelectedTileLabel;
    }

    /// <summary>What the stacked sets show, so they are rebuilt only when it changes.</summary>
    private string Signature(WorldRegion? region)
    {
        if (region is null)
        {
            return "";
        }

        var sets = string.Join(separator: ',', values: region.Sets);
        var catalog = string.Join(separator: ',', values: _state.TileSetNames);
        return $"{_state.ActiveIsSecondary}|{region.Name}|{sets}|{catalog}";
    }

    private void Rebuild()
    {
        SuspendLayout();
        foreach (var control in _sets)
        {
            Controls.Remove(control);
            control.Dispose();
        }

        _sets.Clear();
        var region = _state.ActiveRegion;
        _shown = Signature(region);

        var top = _layers.Bottom;
        if (region is not null)
        {
            foreach (var set in region.Sets)
            {
                top = AddSet(set, top);
            }

            var add = new Button { Text = "Add Tile Set", AutoSize = true, Location = new Point(x: Gap, y: top) };
            add.Enabled = _listAddable.Execute(_state).Count > 0;
            add.Click += (_, _) => ShowAddMenu(add);
            _sets.Add(add);
            Controls.Add(add);
            top = add.Bottom + Gap;
        }

        _typeLabel.Location = new Point(x: Gap, y: top);
        _typeLabel.Text = _state.SelectedTileLabel;
        ResumeLayout();
    }

    /// <summary>Adds one set's name, Remove button and grid below <paramref name="top"/>; returns where the next starts.</summary>
    private int AddSet(string set, int top)
    {
        var title = new Label { Text = set, AutoSize = true, Location = new Point(x: Gap, y: top + 6) };
        var remove = new Button { Text = "Remove", AutoSize = true, Location = new Point(x: 230, y: top) };
        remove.Click += (_, _) => Remove(set);

        var grid = new Panel { Location = new Point(x: Gap, y: remove.Bottom + Gap) };
        if (_state.TileSheetOf(set) is { } sheet)
        {
            var rows = (sheet.Types.Keys.DefaultIfEmpty().Max() + sheet.Columns - 1) / sheet.Columns;
            grid.Size = new Size(
                width: sheet.Columns * DrawTilePalette.CellSize,
                height: rows * DrawTilePalette.CellSize
            );
        }

        grid.Paint += (_, e) => _draw.Execute(e.Graphics, _state, set);
        grid.MouseDown += (_, e) =>
        {
            if (e.Button == MouseButtons.Left && _pick.Execute(_state, point: e.Location, set))
            {
                // Selecting repaints every grid, as only one set holds the outline.
                foreach (var other in _sets.OfType<Panel>())
                {
                    other.Invalidate();
                }

                _typeLabel.Text = _state.SelectedTileLabel;
            }
        };

        Controls.AddRange([title, remove, grid]);
        _sets.AddRange([title, remove, grid]);
        return grid.Bottom + Gap;
    }

    private void ShowAddMenu(Control anchor)
    {
        var menu = new ContextMenuStrip();
        foreach (var name in _listAddable.Execute(_state))
        {
            menu.Items.Add(
                text: name,
                image: null,
                onClick: (_, _) =>
                {
                    if (_add.Execute(_state, name))
                    {
                        Changed();
                    }
                }
            );
        }

        menu.Show(control: anchor, position: new Point(x: 0, y: anchor.Height));
    }

    private void Remove(string set)
    {
        if (_remove.Execute(_state, name: set) is { } refusal)
        {
            MessageBox.Show(owner: this, text: refusal, caption: "Cannot remove tile set");
            return;
        }

        Changed();
    }

    /// <summary>Redraws the panel and tells the form, which shows the unsaved mark.</summary>
    private void Changed()
    {
        ShowSelection();
        Edited?.Invoke(sender: this, e: EventArgs.Empty);
    }
}
