namespace Beacon.AnimationEditor.Views;

/// <summary>
/// The editor window: the menu bar, the frame canvas and a status line. It only wires menus, keys and a timer to
/// Commands. Left and Right step through the frames; Delete removes the damage
/// or weakspot hitbox while editing it; Ctrl+O opens another sheet and Ctrl+S saves.
/// </summary>
[ExceedsDependencyLimit("the window wires each menu item to its own Command; grouping them would be artificial")]
public sealed class EditorForm : Form
{
    private readonly EditorState _state;
    private readonly PixelCanvas _canvas;
    private readonly SaveAnimationDocument _saveAnimationDocument;
    private readonly OpenSpriteSheet _openSpriteSheet;
    private readonly ResolveUnsavedChanges _resolveUnsavedChanges;
    private readonly SelectAnimation _selectAnimation;
    private readonly StepFrame _stepFrame;
    private readonly SetEditMode _setEditMode;
    private readonly ToggleAnimation _toggleAnimation;
    private readonly DescribeFrame _describeFrame;
    private readonly RemoveOptionalHitbox _removeOptionalHitbox;

    private readonly ToolStripMenuItem _openItem = new("&Open...");
    private readonly ToolStripMenuItem _animationMenu = new("Select &Animation");
    private readonly ToolStripMenuItem _frameMenu = new("Select &Frame");
    private readonly ToolStripMenuItem _editMenu = new("&Edit");
    private readonly ToolStripMenuItem _animateItem = new("A&nimate");
    private readonly ToolStripMenuItem _saveItem = new("&Save");
    private readonly ToolStripStatusLabel _status = new();
    private readonly System.Windows.Forms.Timer _timer = new();

    public EditorForm(
        EditorState state,
        PixelCanvas canvas,
        SaveAnimationDocument saveAnimationDocument,
        OpenSpriteSheet openSpriteSheet,
        ResolveUnsavedChanges resolveUnsavedChanges,
        SelectAnimation selectAnimation,
        StepFrame stepFrame,
        SetEditMode setEditMode,
        ToggleAnimation toggleAnimation,
        DescribeFrame describeFrame,
        RemoveOptionalHitbox removeOptionalHitbox)
    {
        _state = state;
        _canvas = canvas;
        _saveAnimationDocument = saveAnimationDocument;
        _openSpriteSheet = openSpriteSheet;
        _resolveUnsavedChanges = resolveUnsavedChanges;
        _selectAnimation = selectAnimation;
        _stepFrame = stepFrame;
        _setEditMode = setEditMode;
        _toggleAnimation = toggleAnimation;
        _describeFrame = describeFrame;
        _removeOptionalHitbox = removeOptionalHitbox;

        ClientSize = new Size(width: 560, height: 800);
        KeyPreview = true;

        _animationMenu.DropDownOpening += (_, _) => FillAnimationMenu();
        _animationMenu.DropDownItems.Add("(none)");
        _frameMenu.DropDownOpening += (_, _) => FillFrameMenu();
        _frameMenu.DropDownItems.Add("(none)");
        foreach (var mode in Enum.GetValues<EditMode>())
        {
            _editMenu.DropDownItems.Add(new ToolStripMenuItem(
                text: mode switch
                {
                    EditMode.DamageHitbox => "Damage Hitbox",
                    EditMode.WeakspotHitbox => "Weakspot Hitbox",
                    _ => mode.ToString(),
                },
                image: null,
                onClick: (_, _) => Run(() => _setEditMode.Execute(_state, mode))
            ) { Tag = mode });
        }

        _editMenu.DropDownOpening += (_, _) =>
        {
            foreach (ToolStripMenuItem item in _editMenu.DropDownItems)
            {
                item.Checked = (EditMode)item.Tag! == _state.Mode;
            }
        };
        _animateItem.Click += (_, _) => Run(() => _toggleAnimation.Execute(_state));
        _openItem.Click += (_, _) => Open();
        _saveItem.Click += (_, _) => Save();
        _timer.Tick += (_, _) => Run(() => _stepFrame.Execute(_state, delta: 1));
        _canvas.FrameEdited += (_, _) => ShowState();

        var menu = new MenuStrip();
        menu.Items.AddRange([_openItem, _animationMenu, _frameMenu, _editMenu, _animateItem, _saveItem]);
        var statusBar = new StatusStrip();
        statusBar.Items.Add(_status);
        Controls.Add(_canvas);
        Controls.Add(statusBar);
        Controls.Add(menu);
        MainMenuStrip = menu;
        ShowState();
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        switch (keyData)
        {
            case Keys.Left:
                Run(() => _stepFrame.Execute(_state, delta: -1));
                return true;
            case Keys.Right:
                Run(() => _stepFrame.Execute(_state, delta: 1));
                return true;
            case Keys.Delete:
                Run(() => _removeOptionalHitbox.Execute(_state));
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

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _timer.Dispose();
        }

        base.Dispose(disposing);
    }

    private void FillAnimationMenu()
    {
        _animationMenu.DropDownItems.Clear();
        foreach (var name in _state.Document.Animations.Keys)
        {
            _animationMenu.DropDownItems.Add(new ToolStripMenuItem(
                text: name,
                image: null,
                onClick: (_, _) => Run(() => _selectAnimation.Execute(_state, animationName: name))
            )
            {
                Checked = name == _state.AnimationName,
            });
        }
    }

    private void FillFrameMenu()
    {
        _frameMenu.DropDownItems.Clear();
        for (var index = 0; index < _state.Frames.Count; index++)
        {
            var target = index;
            _frameMenu.DropDownItems.Add(new ToolStripMenuItem(
                text: $"Frame {index + 1}",
                image: null,
                onClick: (_, _) => Run(() => _stepFrame.Execute(_state, delta: target - _state.FrameIndex))
            )
            {
                Checked = index == _state.FrameIndex,
            });
        }
    }

    private void Open()
    {
        _timer.Stop();
        using var dialog = new OpenFileDialog
        {
            Filter = "Sprite sheets (*.json)|*.json",
            InitialDirectory = Path.GetDirectoryName(_state.Document.Path),
        };

        if (dialog.ShowDialog(this) == DialogResult.OK && MayDiscardDocument("opening another sheet"))
        {
            try
            {
                _openSpriteSheet.Execute(_state, jsonPath: dialog.FileName);
            }
            catch (Exception exception)
            {
                // Any unreadable or malformed file: say why and keep the open sheet.
                MessageBox.Show(
                    owner: this,
                    text: exception.Message,
                    caption: "Open failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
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
            MessageBox.Show(
                owner: this,
                text: exception.Message,
                caption: "Save failed",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
            return false;
        }
    }

    private void Save()
    {
        try
        {
            Run(() => _saveAnimationDocument.Execute(_state));
        }
        catch (IOException exception)
        {
            MessageBox.Show(
                owner: this,
                text: exception.Message,
                caption: "Save failed",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
    }

    private void Run(Action command)
    {
        command();
        ShowState();
    }

    private void ShowState()
    {
        Text = $"Beacon Animation Editor - {Path.GetFileName(_state.Document.Path)}{(_state.Dirty ? " *" : "")}";
        _status.Text = $"{_describeFrame.Execute(_state)}   [edit: {_state.Mode}]";
        _animateItem.Checked = _state.Animating;
        _timer.Interval = _state.FrameMilliseconds;
        _timer.Enabled = _state.Animating;
        _canvas.Invalidate();
    }
}
