namespace Beacon.WorldMapEditor.Views;

/// <summary>
/// The editor window: the menu bar (Save, the Regions, Tiles or Beacons mode and, in Beacons mode, Add Beacon), the region list, the world canvas, the settings panel and a status line. The arrow
/// keys pan unless a setting or the list has focus; F2 renames the selected region, Delete removes it, Escape deselects
/// it and Ctrl+S saves,
/// saying in the status line how many region files it wrote and removed.
/// </summary>
[ExceedsDependencyLimit("the window wires each action to its own Command; grouping them would be artificial")]
public sealed class EditorForm : Form
{
    private const int KeyPanPixels = 64;

    private readonly EditorState _state;
    private readonly WorldView _view;
    private readonly WorldCanvas _canvas;
    private readonly SettingsPanel _settings;
    private readonly DescribeCursor _describeCursor;
    private readonly SaveWorld _save;
    private readonly ResolveUnsavedChanges _resolveUnsavedChanges;
    private readonly RegionsPanel _regions;
    private readonly AddWorldRegion _addRegion;
    private readonly RenameWorldRegion _renameRegion;
    private readonly DeleteWorldRegion _deleteRegion;
    private readonly SelectWorldRegion _selectRegion;
    private readonly DescribeSave _describeSave;
    private readonly ToolStripStatusLabel _status = new();
    private readonly ToolStripButton _addBeacon = new("&Add Beacon") { Visible = false };
    private readonly ToolStripStatusLabel _saved = new();
    private readonly DescribeUnsavedTiles _describeUnsavedTiles;
    private readonly ToolStripStatusLabel _unsavedTiles = new() { ForeColor = Color.Firebrick };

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
        DescribeSave describeSave,
        DescribeUnsavedTiles describeUnsavedTiles)
    {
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
        _describeSave = describeSave;
        _describeUnsavedTiles = describeUnsavedTiles;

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
        _canvas.Moved += (_, _) => ShowStatus();

        _settings.Edited += (_, _) =>
        {
            _canvas.Invalidate();
            ShowState();
        };

        _canvas.Edited += (_, _) => ShowState();
        _canvas.RegionDrawn += Add;
        _regions.Picked += index =>
        {
            _selectRegion.Execute(_state, index);
            ShowState();
        };
        _regions.RenameAsked += (_, _) => Rename();
        _regions.DeleteAsked += (_, _) => Delete();

        Controls.Add(_canvas);
        Controls.Add(_regions);
        Controls.Add(_settings);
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

        // In a setting Delete and the arrows edit the text.
        if (_settings.ContainsFocus)
        {
            return base.ProcessCmdKey(ref msg, keyData);
        }

        if (keyData == Keys.Delete)
        {
            Delete();
            return true;
        }

        if (keyData == Keys.Escape && _state.Drag is null)
        {
            _selectRegion.Execute(_state, index: -1);
            ShowState();
            return true;
        }

        // In the list the arrows choose a region.
        if (_regions.ContainsFocus)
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
        var mode = new ToolStripMenuItem("&Mode");
        foreach (var choice in Enum.GetValues<EditorMode>())
        {
            var item = new ToolStripMenuItem(choice.ToString()) { Checked = choice == _state.Mode };
            item.Click += (_, _) =>
            {
                _state.Mode = choice;
                foreach (ToolStripMenuItem other in mode.DropDownItems)
                {
                    other.Checked = other == item;
                }

                _addBeacon.Visible = choice == EditorMode.Beacons;
                _canvas.Invalidate();
            };
            mode.DropDownItems.Add(item);
        }

        return mode;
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
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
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
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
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
        AskName(title: "New region", name: "", apply: name => _addRegion.Execute(_state, name, bounds));
        _state.Ghost = null;
        ShowState();
    }

    private void Rename()
    {
        var index = _state.SelectedRegion;
        if (_state.Drag is null && index >= 0 && index < _state.Regions.Count)
        {
            AskName(
                title: "Rename region",
                name: _state.Regions[index].Name,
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
        _regions.ShowRegions();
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
