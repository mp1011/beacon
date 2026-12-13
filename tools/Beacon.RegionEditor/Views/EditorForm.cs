namespace Beacon.RegionEditor.Views;

/// <summary>
/// The editor window: the menu bar, the sheet canvas, the region list and a status line. It only wires menus, keys and
/// the list to Commands. Arrows move the selected region and Shift+arrows resize it; F2 or a double-click in the list
/// renames it; Escape deselects; Ctrl+O opens another sheet and Ctrl+S saves.
/// </summary>
[ExceedsDependencyLimit("the window wires each action to its own Command; grouping them would be artificial")]
public sealed class EditorForm : Form
{
    private readonly EditorState _state;
    private readonly SheetCanvas _canvas;
    private readonly SaveRegionDocument _saveRegionDocument;
    private readonly OpenRegionSheet _openRegionSheet;
    private readonly ResolveUnsavedChanges _resolveUnsavedChanges;
    private readonly SelectRegion _selectRegion;
    private readonly NudgeRegion _nudgeRegion;
    private readonly AddRegion _addRegion;
    private readonly RenameRegion _renameRegion;
    private readonly DescribeSelection _describeSelection;

    private readonly ListBox _list = new() { Dock = DockStyle.Right, Width = 200, IntegralHeight = false };
    private readonly ToolStripStatusLabel _status = new();
    private bool _showing;

    public EditorForm(
        EditorState state,
        SheetCanvas canvas,
        SaveRegionDocument saveRegionDocument,
        OpenRegionSheet openRegionSheet,
        ResolveUnsavedChanges resolveUnsavedChanges,
        SelectRegion selectRegion,
        NudgeRegion nudgeRegion,
        AddRegion addRegion,
        RenameRegion renameRegion,
        DescribeSelection describeSelection)
    {
        _state = state;
        _canvas = canvas;
        _saveRegionDocument = saveRegionDocument;
        _openRegionSheet = openRegionSheet;
        _resolveUnsavedChanges = resolveUnsavedChanges;
        _selectRegion = selectRegion;
        _nudgeRegion = nudgeRegion;
        _addRegion = addRegion;
        _renameRegion = renameRegion;
        _describeSelection = describeSelection;

        ClientSize = new Size(width: 1000, height: 560);
        KeyPreview = true;

        var menu = new MenuStrip();
        menu.Items.Add(new ToolStripMenuItem(text: "&Open...", image: null, onClick: (_, _) => Open()));
        menu.Items.Add(new ToolStripMenuItem(text: "&Rename...", image: null, onClick: (_, _) => Rename()));
        menu.Items.Add(new ToolStripMenuItem(text: "&Save", image: null, onClick: (_, _) => Save()));
        var statusBar = new StatusStrip();
        statusBar.Items.Add(_status);

        _list.SelectedIndexChanged += (_, _) =>
        {
            if (!_showing)
            {
                Run(() => _selectRegion.Execute(_state, index: _list.SelectedIndex));
            }
        };
        _list.DoubleClick += (_, _) => Rename();
        _canvas.Edited += (_, _) => ShowState();
        _canvas.RegionDrawn += Add;

        Controls.Add(_canvas);
        Controls.Add(_list);
        Controls.Add(statusBar);
        Controls.Add(menu);
        MainMenuStrip = menu;
        ShowState();
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        var resize = keyData.HasFlag(Keys.Shift);
        switch (keyData & ~Keys.Shift)
        {
            case Keys.Left:
                Run(() => _nudgeRegion.Execute(_state, dx: -1, dy: 0, resize));
                return true;
            case Keys.Right:
                Run(() => _nudgeRegion.Execute(_state, dx: 1, dy: 0, resize));
                return true;
            case Keys.Up:
                Run(() => _nudgeRegion.Execute(_state, dx: 0, dy: -1, resize));
                return true;
            case Keys.Down:
                Run(() => _nudgeRegion.Execute(_state, dx: 0, dy: 1, resize));
                return true;
            case Keys.F2:
                Rename();
                return true;
            case Keys.Escape:
                Run(() => _selectRegion.Execute(_state, index: -1));
                return true;
            case Keys.Control | Keys.O:
                Open();
                return true;
            case Keys.Control | Keys.S:
                Save();
                return true;
            default:
                return base.ProcessCmdKey(ref msg, keyData);
        }
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        base.OnFormClosing(e);
        e.Cancel = !MayDiscardDocument("closing");
    }

    private void Add(PixelRect rect)
    {
        // Kept outlined while the dialog asks for its name.
        _state.NewRect = rect;
        ShowState();
        AskName(title: "New region", name: "", apply: name => _addRegion.Execute(_state, name, rect));
        _state.NewRect = null;
        ShowState();
    }

    private void Rename()
    {
        if (_state.Selected is { } selected)
        {
            AskName(title: "Rename region", selected.Name, apply: name => _renameRegion.Execute(_state, name));
            ShowState();
        }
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

            ShowError(caption: title, text: error);
        }
    }

    private void Open()
    {
        using var dialog = new OpenFileDialog
        {
            Filter = "Region sheets (*.json)|*.json",
            InitialDirectory = Path.GetDirectoryName(_state.Document.Path),
        };

        if (dialog.ShowDialog(this) == DialogResult.OK && MayDiscardDocument("opening another sheet"))
        {
            try
            {
                _openRegionSheet.Execute(_state, jsonPath: dialog.FileName);
            }
            catch (Exception exception)
            {
                // Any unreadable or malformed file: say why and keep the open sheet.
                ShowError(caption: "Open failed", text: exception.Message);
            }
        }

        ShowState();
    }

    /// <summary>False if the user cancels, or asks to save and the save fails.</summary>
    private bool MayDiscardDocument(string action)
    {
        try
        {
            return _resolveUnsavedChanges.Execute(
                _state,
                ask: () => MessageBox.Show(
                    owner: this,
                    text: $"Save changes before {action}? No discards them.",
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
            ShowError(caption: "Save failed", text: exception.Message);
            return false;
        }
    }

    private void Save()
    {
        try
        {
            Run(() => _saveRegionDocument.Execute(_state));
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            ShowError(caption: "Save failed", text: exception.Message);
        }
    }

    private void ShowError(string caption, string text) =>
        MessageBox.Show(
            owner: this,
            text: text,
            caption: caption,
            MessageBoxButtons.OK,
            MessageBoxIcon.Error
        );

    private void Run(Action command)
    {
        command();
        ShowState();
    }

    private void ShowState()
    {
        Text = $"Beacon Region Editor - {Path.GetFileName(_state.Document.Path)}{(_state.Dirty ? " *" : "")}";
        _status.Text = _describeSelection.Execute(_state);
        ShowList();
        _canvas.Invalidate();
    }

    private void ShowList()
    {
        // Setting the list raises SelectedIndexChanged, which must not be taken for the user's choice.
        _showing = true;
        var names = _state.Document.Regions.Select(region => region.Name).ToArray();
        if (!names.SequenceEqual(_list.Items.Cast<string>()))
        {
            _list.Items.Clear();
            _list.Items.AddRange(names);
        }

        _list.SelectedIndex = _state.SelectedIndex;
        _showing = false;
    }
}
