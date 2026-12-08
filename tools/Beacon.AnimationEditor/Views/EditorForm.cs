namespace Beacon.AnimationEditor.Views;

/// <summary>
/// The editor window: the menu bar, the frame canvas and a status line. It only wires menus, keys and a timer to
/// Commands. Left and Right step through the frames; Ctrl+S saves.
/// </summary>
[ExceedsDependencyLimit("the window wires each menu item to its own Command; grouping them would be artificial")]
public sealed class EditorForm : Form
{
    /// <summary>The game shows each frame for 10 fixed steps of 1/60 s.</summary>
    private const int FrameMilliseconds = 1000 / 6;

    private readonly EditorState _state;
    private readonly PixelCanvas _canvas;
    private readonly SaveAnimationDocument _saveAnimationDocument;
    private readonly SelectAnimation _selectAnimation;
    private readonly StepFrame _stepFrame;
    private readonly SetEditMode _setEditMode;
    private readonly ToggleAnimation _toggleAnimation;
    private readonly DescribeFrame _describeFrame;

    private readonly ToolStripMenuItem _animationMenu = new("Select &Animation");
    private readonly ToolStripMenuItem _frameMenu = new("Select &Frame");
    private readonly ToolStripMenuItem _editMenu = new("&Edit");
    private readonly ToolStripMenuItem _animateItem = new("A&nimate");
    private readonly ToolStripMenuItem _saveItem = new("&Save");
    private readonly ToolStripStatusLabel _status = new();
    private readonly System.Windows.Forms.Timer _timer = new() { Interval = FrameMilliseconds };

    public EditorForm(
        EditorState state,
        PixelCanvas canvas,
        SaveAnimationDocument saveAnimationDocument,
        SelectAnimation selectAnimation,
        StepFrame stepFrame,
        SetEditMode setEditMode,
        ToggleAnimation toggleAnimation,
        DescribeFrame describeFrame)
    {
        _state = state;
        _canvas = canvas;
        _saveAnimationDocument = saveAnimationDocument;
        _selectAnimation = selectAnimation;
        _stepFrame = stepFrame;
        _setEditMode = setEditMode;
        _toggleAnimation = toggleAnimation;
        _describeFrame = describeFrame;

        ClientSize = new Size(560, 800);
        KeyPreview = true;

        _animationMenu.DropDownOpening += (_, _) => FillAnimationMenu();
        _animationMenu.DropDownItems.Add("(none)");
        _frameMenu.DropDownOpening += (_, _) => FillFrameMenu();
        _frameMenu.DropDownItems.Add("(none)");
        foreach (var mode in Enum.GetValues<EditMode>())
        {
            _editMenu.DropDownItems.Add(new ToolStripMenuItem(mode.ToString(), null, (_, _) => Run(() => _setEditMode.Execute(_state, mode))) { Tag = mode });
        }

        _editMenu.DropDownOpening += (_, _) =>
        {
            foreach (ToolStripMenuItem item in _editMenu.DropDownItems)
            {
                item.Checked = (EditMode)item.Tag! == _state.Mode;
            }
        };
        _animateItem.Click += (_, _) => Run(() => _toggleAnimation.Execute(_state));
        _saveItem.Click += (_, _) => Save();
        _timer.Tick += (_, _) => Run(() => _stepFrame.Execute(_state, 1));
        _canvas.FrameEdited += (_, _) => ShowState();

        var menu = new MenuStrip();
        menu.Items.AddRange([_animationMenu, _frameMenu, _editMenu, _animateItem, _saveItem]);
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
                Run(() => _stepFrame.Execute(_state, -1));
                return true;
            case Keys.Right:
                Run(() => _stepFrame.Execute(_state, 1));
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
        if (!_state.Dirty)
        {
            return;
        }

        var answer = MessageBox.Show(this, "Save changes before closing?", Text, MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
        if (answer == DialogResult.Yes)
        {
            Save();
        }

        e.Cancel = answer == DialogResult.Cancel;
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
            _animationMenu.DropDownItems.Add(new ToolStripMenuItem(name, null, (_, _) => Run(() => _selectAnimation.Execute(_state, name)))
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
            _frameMenu.DropDownItems.Add(new ToolStripMenuItem($"Frame {index + 1}", null, (_, _) => Run(() => _stepFrame.Execute(_state, target - _state.FrameIndex)))
            {
                Checked = index == _state.FrameIndex,
            });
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
            MessageBox.Show(this, exception.Message, "Save failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
        _timer.Enabled = _state.Animating;
        _canvas.Invalidate();
    }
}
