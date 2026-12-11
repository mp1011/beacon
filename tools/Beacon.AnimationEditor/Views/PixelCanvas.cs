namespace Beacon.AnimationEditor.Views;

/// <summary>
/// Shows the frame and turns mouse drags into edits. The view is chosen afresh on every paint (<see cref="ChooseFrameView"/>),
/// except during a drag, which keeps the view it began with so the edge being dragged stays under the mouse.
/// </summary>
[ExceedsDependencyLimit("the canvas wires each mouse action to its own Command; grouping them would be artificial")]
public sealed class PixelCanvas : Panel
{
    private readonly EditorState _state;
    private readonly SheetImage _sheet;
    private readonly ChooseFrameView _chooseFrameView;
    private readonly DrawFrameView _drawFrameView;
    private readonly FindDragHandle _findDragHandle;
    private readonly BeginDrag _beginDrag;
    private readonly ContinueDrag _continueDrag;
    private readonly EndDrag _endDrag;

    public PixelCanvas(
        EditorState state,
        SheetImage sheet,
        ChooseFrameView chooseFrameView,
        DrawFrameView drawFrameView,
        FindDragHandle findDragHandle,
        BeginDrag beginDrag,
        ContinueDrag continueDrag,
        EndDrag endDrag)
    {
        _state = state;
        _sheet = sheet;
        _chooseFrameView = chooseFrameView;
        _drawFrameView = drawFrameView;
        _findDragHandle = findDragHandle;
        _beginDrag = beginDrag;
        _continueDrag = continueDrag;
        _endDrag = endDrag;
        DoubleBuffered = true;
        ResizeRedraw = true;
        Dock = DockStyle.Fill;
        BackColor = DrawFrameView.BackgroundColor;
    }

    /// <summary>Raised when a mouse action changed the frame or the drag state.</summary>
    public event EventHandler? FrameEdited;

    private FrameView View => _state.Drag?.View ?? _chooseFrameView.Execute(canvas: ClientSize, _state);

    protected override void OnPaint(PaintEventArgs e)
    {
        if (_sheet.Image is { } image)
        {
            _drawFrameView.Execute(e.Graphics, _state, sheet: image, View);
        }
        else
        {
            e.Graphics.Clear(DrawFrameView.BackgroundColor);
        }
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (e.Button == MouseButtons.Left && _beginDrag.Execute(_state, View, screen: e.Location))
        {
            Capture = true;
            Edited();
        }
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        if (_state.Drag is not null)
        {
            _continueDrag.Execute(_state, screen: e.Location);
            Edited();
        }
        else
        {
            Cursor = CursorFor(_findDragHandle.Execute(_state, View, screen: e.Location));
        }
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        if (_state.Drag is not null)
        {
            _endDrag.Execute(_state);
            Capture = false;
            Edited();
        }
    }

    private void Edited()
    {
        Invalidate();
        FrameEdited?.Invoke(sender: this, e: EventArgs.Empty);
    }

    private static Cursor CursorFor(DragHandle handle) => handle switch
    {
        DragHandle.RegionLeft or DragHandle.RegionRight => Cursors.SizeWE,
        DragHandle.RegionTop or DragHandle.RegionBottom => Cursors.SizeNS,
        DragHandle.HitboxTopLeft or DragHandle.HitboxBottomRight => Cursors.SizeNWSE,
        DragHandle.HitboxTopRight or DragHandle.HitboxBottomLeft => Cursors.SizeNESW,
        DragHandle.HitboxMove => Cursors.SizeAll,
        DragHandle.Origin or DragHandle.NewHitbox => Cursors.Cross,
        _ => Cursors.Default,
    };
}
