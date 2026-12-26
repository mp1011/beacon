namespace Beacon.WorldMapEditor.Views;

/// <summary>
/// The editor window: the menu bar (Save, the Regions, Secondary Regions, Tiles, Beacons, Object Placement or View Light Levels mode
/// and, in Beacons mode, Add Beacon), the region
/// and Beacon lists, the world canvas, the settings panel (the tile palette in Tiles mode; beside it the Dark Level sliders in
/// View Light Levels mode and the enemy types in Object Placement mode) and a status line. The arrow keys pan unless a setting, a slider or a list
/// has focus; F2 renames the selected region, Delete removes it (or the selected Beacon or enemy, see
/// <see cref="ChooseDeleteTarget"/>), Escape deselects all three and Ctrl+S saves, saying in the status line how many region files it wrote and removed.
/// </summary>
[ExceedsDependencyLimit("the window wires each action to its own Command; grouping them would be artificial")]
public sealed class EditorForm : Form
{
    private const int KeyPanPixels = 64;

    private readonly EditorState _state;
    private readonly WorldView _view;
    private readonly WorldCanvas _canvas;
    private readonly SettingsPanel _settings;
    private readonly TilePalettePanel _palette;
    private readonly DescribeCursor _describeCursor;
    private readonly SaveWorld _save;
    private readonly ResolveUnsavedChanges _resolveUnsavedChanges;
    private readonly RegionsPanel _regions;
    private readonly BeaconsPanel _beacons;
    private readonly RegionPropertiesPanel _properties;
    private readonly DeleteWorldBeacon _deleteBeacon;
    private readonly DeleteWorldEnemy _deleteEnemy;
    private readonly ChooseDeleteTarget _chooseDeleteTarget;
    private readonly ToolStripMenuItem _modeMenu = new("&Mode");
    private readonly AddWorldRegion _addRegion;
    private readonly RenameWorldRegion _renameRegion;
    private readonly DeleteWorldRegion _deleteRegion;
    private readonly SelectWorldRegion _selectRegion;
    private readonly PickRegionEntry _pickRegion;
    private readonly NarrowSelectionToOne _narrowSelection;
    private readonly DescribeSave _describeSave;
    private readonly ToolStripStatusLabel _status = new();
    private readonly ToolStripButton _addBeacon = new("&Add Beacon") { Visible = false };
    private readonly ToolStripStatusLabel _saved = new();
    private readonly DescribeUnsavedTiles _describeUnsavedTiles;
    private readonly ToolStripStatusLabel _unsavedTiles = new() { ForeColor = Color.Firebrick };
    private readonly NameEditorMode _nameMode;
    private readonly SetBeaconLit _setBeaconLit;
    private readonly RefreshLightLevels _refreshLightLevels;
    private readonly DarkBandsPanel _darkBands;
    private readonly ObjectsPanel _objects;
    private readonly DescribeUnsavedEnemies _describeUnsavedEnemies;
    private readonly FindBrokenWorldSlants _findBrokenSlants;
    private readonly DescribeBrokenSlants _describeBrokenSlants;
    private readonly ToolStripStatusLabel _brokenSlants = new() { ForeColor = Color.Firebrick };
    private readonly ToolStripStatusLabel _unsavedEnemies = new() { ForeColor = Color.Firebrick };

    public EditorForm(
        EditorState state,
        WorldView view,
        WorldCanvas canvas,
        SettingsPanel settings,
        DescribeCursor describeCursor,
        SaveWorld save,
        ResolveUnsavedChanges resolveUnsavedChanges,
        RegionsPanel regions,
        AddWorldRegion addRegion,
        RenameWorldRegion renameRegion,
        DeleteWorldRegion deleteRegion,
        SelectWorldRegion selectRegion,
        PickRegionEntry pickRegion,
        NarrowSelectionToOne narrowSelection,
        DescribeSave describeSave,
        DescribeUnsavedTiles describeUnsavedTiles,
        BeaconsPanel beacons,
        DeleteWorldBeacon deleteBeacon,
        TilePalettePanel palette,
        RegionPropertiesPanel properties,
        NameEditorMode nameMode,
        SetBeaconLit setBeaconLit,
        RefreshLightLevels refreshLightLevels,
        DarkBandsPanel darkBands,
        ObjectsPanel objects,
        DescribeUnsavedEnemies describeUnsavedEnemies,
        DeleteWorldEnemy deleteEnemy,
        ChooseDeleteTarget chooseDeleteTarget,
        FindBrokenWorldSlants findBrokenSlants,
        DescribeBrokenSlants describeBrokenSlants)
    {
        _findBrokenSlants = findBrokenSlants;
        _describeBrokenSlants = describeBrokenSlants;
        _deleteEnemy = deleteEnemy;
        _chooseDeleteTarget = chooseDeleteTarget;
        _objects = objects;
        _describeUnsavedEnemies = describeUnsavedEnemies;
        _nameMode = nameMode;
        _setBeaconLit = setBeaconLit;
        _refreshLightLevels = refreshLightLevels;
        _darkBands = darkBands;
        _state = state;
        _view = view;
        _canvas = canvas;
        _settings = settings;
        _describeCursor = describeCursor;
        _save = save;
        _resolveUnsavedChanges = resolveUnsavedChanges;
        _regions = regions;
        _addRegion = addRegion;
        _renameRegion = renameRegion;
        _deleteRegion = deleteRegion;
        _selectRegion = selectRegion;
        _pickRegion = pickRegion;
        _narrowSelection = narrowSelection;
        _describeSave = describeSave;
        _describeUnsavedTiles = describeUnsavedTiles;
        _beacons = beacons;
        _deleteBeacon = deleteBeacon;
        _palette = palette;
        _properties = properties;

        ClientSize = new Size(width: 1280, height: 760);
        KeyPreview = true;

        var menu = new MenuStrip();
        menu.Items.Add(new ToolStripMenuItem(text: "&Save", image: null, onClick: (_, _) => Save()));
        menu.Items.Add(ModeMenu());
        _addBeacon.Click += (_, _) => _canvas.AddBeacon();
        menu.Items.Add(_addBeacon);
        var statusBar = new StatusStrip();
        statusBar.Items.Add(_status);
        statusBar.Items.Add(_saved);
        statusBar.Items.Add(_unsavedTiles);
        statusBar.Items.Add(_unsavedEnemies);
        statusBar.Items.Add(_brokenSlants);
        _canvas.Moved += (_, _) => ShowStatus();

        _settings.Edited += (_, _) =>
        {
            _canvas.Invalidate();
            ShowState();
        };

        _canvas.Edited += (_, _) => ShowState();
        _properties.Edited += (_, _) => ShowState();
        _darkBands.Edited += (_, _) => ShowState();
        _objects.AddAsked += type => _canvas.AddEnemy(type);
        _palette.Edited += (_, _) => _canvas.Invalidate();
        _canvas.RegionDrawn += Add;
        _regions.Picked += row =>
        {
            _pickRegion.Execute(_state, row);
            _canvas.ShowPickedRegion();
            ShowState();
        };
        _regions.RenameAsked += (_, _) => Rename();
        _regions.DeleteAsked += (_, _) => Delete();

        _beacons.Picked += index =>
        {
            // Only their mode outlines the selected one.
            SetMode(EditorMode.Beacons);
            _canvas.SelectBeacon(index);
            ShowState();
        };
        _beacons.DeleteAsked += (_, _) => DeleteBeacon();
        _beacons.LitChanged += (index, lit) =>
        {
            _setBeaconLit.Execute(_state, index, lit);
            ShowState();
        };

        // The two lists share the left side.
        var lists = new Panel { Dock = DockStyle.Left, Width = 180 };
        _regions.Dock = DockStyle.Fill;
        lists.Controls.Add(_regions);
        lists.Controls.Add(_beacons);

        Controls.Add(_canvas);
        Controls.Add(lists);
        Controls.Add(_properties);
        Controls.Add(_darkBands);
        Controls.Add(_objects);
        Controls.Add(_settings);
        _palette.Visible = _state.Mode == EditorMode.Tiles;
        _properties.Visible = _state.Mode is EditorMode.Regions or EditorMode.SecondaryRegions;
        _darkBands.Visible = _state.Mode == EditorMode.ViewLightLevels;
        _objects.Visible = _state.Mode == EditorMode.ObjectPlacement;
        Controls.Add(_palette);
        Controls.Add(statusBar);
        Controls.Add(menu);
        MainMenuStrip = menu;
        ShowState();
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        // So that the arrows pan from the start.
        _canvas.Focus();
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == (Keys.Control | Keys.S))
        {
            Save();
            return true;
        }

        if (keyData == Keys.F2)
        {
            Rename();
            return true;
        }

        // In a setting Delete and the arrows edit the text; on a slider the arrows move it. Escape closes an open enemy list.
        if (_settings.ContainsFocus || _darkBands.ContainsFocus || _objects.IsListOpen)
        {
            return base.ProcessCmdKey(ref msg, keyData);
        }

        if (keyData == Keys.Delete)
        {
            DeleteSelected();
            return true;
        }

        if (keyData == Keys.Escape && _state.Drag is null && _state.EnemyDrag is null)
        {
            _selectRegion.Execute(_state, index: -1);
            _state.SelectedBeacon = -1;
            _state.SelectedEnemy = -1;
            ShowState();
            return true;
        }

        // In a list the arrows choose from it.
        if (_regions.ContainsFocus || _beacons.ContainsFocus || _objects.ContainsFocus)
        {
            return base.ProcessCmdKey(ref msg, keyData);
        }

        // An arrow looks that way, so the map moves the other way.
        switch (keyData)
        {
            case Keys.Left:
                _canvas.Pan(dx: KeyPanPixels, dy: 0);
                return true;
            case Keys.Right:
                _canvas.Pan(dx: -KeyPanPixels, dy: 0);
                return true;
            case Keys.Up:
                _canvas.Pan(dx: 0, dy: KeyPanPixels);
                return true;
            case Keys.Down:
                _canvas.Pan(dx: 0, dy: -KeyPanPixels);
                return true;
            default:
                return base.ProcessCmdKey(ref msg, keyData);
        }
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        base.OnFormClosing(e);
        e.Cancel = !MayClose();
    }

    private ToolStripMenuItem ModeMenu()
    {
        foreach (var choice in Enum.GetValues<EditorMode>())
        {
            var item = new ToolStripMenuItem(_nameMode.Execute(choice)) { Checked = choice == _state.Mode, Tag = choice };
            item.Click += (_, _) => SetMode(choice);
            _modeMenu.DropDownItems.Add(item);
        }

        return _modeMenu;
    }

    private void SetMode(EditorMode choice)
    {
        if (choice == EditorMode.Tiles && _state.Mode != EditorMode.Tiles)
        {
            _narrowSelection.Execute(_state);
        }

        _state.Mode = choice;
        _state.EditingMask = false;
        foreach (ToolStripMenuItem item in _modeMenu.DropDownItems)
        {
            item.Checked = choice.Equals(item.Tag);
        }

        _addBeacon.Visible = choice == EditorMode.Beacons;
        _palette.Visible = choice == EditorMode.Tiles;
        _settings.Visible = choice != EditorMode.Tiles;
        _properties.Visible = choice is EditorMode.Regions or EditorMode.SecondaryRegions;
        _darkBands.Visible = choice == EditorMode.ViewLightLevels;
        _objects.Visible = choice == EditorMode.ObjectPlacement;
        ShowState();
    }

    /// <summary>False if the user cancels, or asks to save and the save fails.</summary>
    private bool MayClose()
    {
        try
        {
            return _resolveUnsavedChanges.Execute(
                _state,
                ask: () => MessageBox.Show(
                    owner: this,
                    text: "Save changes before closing? No discards them.",
                    caption: Text,
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Question
                ) switch
                {
                    DialogResult.Yes => UnsavedChoice.Save,
                    DialogResult.No => UnsavedChoice.Discard,
                    _ => UnsavedChoice.Cancel,
                }
            );
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or FormatException)
        {
            ShowSaveError(exception);
            return false;
        }
    }

    private void Save()
    {
        try
        {
            var (written, removed) = _save.Execute(_state);
            _saved.Text = _describeSave.Execute(written, removed);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or FormatException)
        {
            ShowSaveError(exception);
        }

        ShowState();
    }

    private void Add(Rectangle bounds)
    {
        // Kept outlined while the dialog asks for its name.
        _state.Ghost = new RegionGhost(bounds, Valid: true);
        ShowState();
        AskName(
            title: _state.Mode == EditorMode.SecondaryRegions ? "New secondary region" : "New region",
            name: "",
            apply: name => _addRegion.Execute(_state, name, bounds)
        );
        _state.Ghost = null;
        ShowState();
    }

    private void Rename()
    {
        var index = _state.ActiveSelected;
        if (_state.Drag is null
            && index >= 0
            && index < _state.ActiveRegions.Count)
        {
            AskName(
                title: "Rename region",
                name: _state.ActiveRegions[index].Name,
                apply: name => _renameRegion.Execute(_state, name)
            );
            ShowState();
        }
    }

    private void Delete()
    {
        _deleteRegion.Execute(_state);
        ShowState();
    }

    /// <summary>Acts on the Delete key.</summary>
    private void DeleteSelected()
    {
        var target = _chooseDeleteTarget.Execute(
            _state.Mode,
            regionListFocused: _regions.ContainsFocus,
            beaconListFocused: _beacons.ContainsFocus
        );
        switch (target)
        {
            case DeleteTarget.Enemy:
                _deleteEnemy.Execute(_state);
                ShowState();
                break;
            case DeleteTarget.Beacon:
                DeleteBeacon();
                break;
            default:
                Delete();
                break;
        }
    }

    private void DeleteBeacon()
    {
        _deleteBeacon.Execute(_state);
        ShowState();
    }

    /// <summary>Asks until <paramref name="apply"/> accepts the name (returns no error) or the user cancels.</summary>
    private void AskName(string title, string name, Func<string, string?> apply)
    {
        while (true)
        {
            using var dialog = new NameDialog(title, name);
            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            name = dialog.RegionName;
            if (apply(name) is not { } error)
            {
                return;
            }

            MessageBox.Show(
                owner: this,
                text: error,
                caption: title,
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
    }

    private void ShowSaveError(Exception exception) =>
        MessageBox.Show(
            owner: this,
            text: exception.Message,
            caption: "Save failed",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error
        );

    private void ShowState()
    {
        // The save message no longer holds once something changes.
        if (_state.Dirty)
        {
            _saved.Text = "";
        }

        Text = $"Beacon World Map Editor{(_state.Dirty ? " *" : "")}";
        ShowStatus();
        _unsavedTiles.Text = _describeUnsavedTiles.Execute(_state);
        _unsavedEnemies.Text = _describeUnsavedEnemies.Execute(_state);
        _state.BrokenSlants = _findBrokenSlants.Execute(_state);
        _brokenSlants.Text = _describeBrokenSlants.Execute(_state.BrokenSlants);
        _regions.ShowRegions();
        _palette.ShowSelection();
        _properties.ShowProperties();
        _darkBands.ShowBands();
        _beacons.ShowBeacons();
        if (_state.Mode == EditorMode.ViewLightLevels)
        {
            // Retraces only the Beacons whose surroundings changed, so the tiles shown are always current.
            Cursor = Cursors.WaitCursor;
            _refreshLightLevels.Execute(_state);
            Cursor = Cursors.Default;
        }

        _canvas.Invalidate();
    }

    private void ShowStatus()
    {
        if (_state.World is { } world)
        {
            _status.Text = _describeCursor.Execute(_view, world, screen: _canvas.Pointer);
        }
    }
}
