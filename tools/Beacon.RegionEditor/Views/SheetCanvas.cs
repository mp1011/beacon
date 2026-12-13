namespace Beacon.RegionEditor.Views;

/// <summary>
/// Shows the sheet and turns mouse drags into edits. The view is fitted on every paint, except during a drag, which
/// keeps the view it began with.
/// </summary>
[ExceedsDependencyLimit("the canvas wires each mouse action to its own Command; grouping them would be artificial")]
public sealed class SheetCanvas : Panel
{
    private readonly EditorState _state;
    private readonly SheetImage _sheet;
    private readonly FitSheetView _fitSheetView;
    private readonly DrawSheetView _drawSheetView;
    private readonly FindDragHandle _findDragHandle;
    private readonly BeginDrag _beginDrag;
    private readonly ContinueDrag _continueDrag;
    private readonly EndDrag _endDrag;

    public SheetCanvas(
        EditorState state,
        SheetImage sheet,
        FitSheetView fitSheetView,
        DrawSheetView drawSheetView,
        FindDragHandle findDragHandle,
        BeginDrag beginDrag,
        ContinueDrag continueDrag,
        EndDrag endDrag)
    {
        _state = state;
        _sheet = sheet;
        _fitSheetView = fitSheetView;
        _drawSheetView = drawSheetView;
        _findDragHandle = findDragHandle;
        _beginDrag = beginDrag;
        _continueDrag = continueDrag;
        _endDrag = endDrag;
        DoubleBuffered = true;
        ResizeRedraw = true;
        Dock = DockStyle.Fill;
        BackColor = DrawSheetView.BackgroundColor;
    }

    /// <summary>Raised when a mouse action changed the selection, a region or the drag state.</summary>
    public event EventHandler? Edited;

    /// <summary>Raised when a new region's rectangle has been dragged out and needs a name.</summary>
    public event Action<PixelRect>? RegionDrawn;

    private SheetView View => _state.Drag?.View ?? _fitSheetView.Execute(canvas: ClientSize, image: _state.ImageSize);

    protected override void OnPaint(PaintEventArgs e)
    {
        if (_sheet.Image is { } image)
        {
            _drawSheetView.Execute(e.Graphics, _state, sheet: image, View);
        }
        else
        {
            e.Graphics.Clear(DrawSheetView.BackgroundColor);
        }
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (e.Button == MouseButtons.Left && _beginDrag.Execute(_state, View, screen: e.Location))
        {
            Capture = true;
            Changed();
        }
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        if (_state.Drag is not null)
        {
            _continueDrag.Execute(_state, screen: e.Location);
            Changed();
        }
        else
        {
            Cursor = CursorFor(_findDragHandle.Execute(_state, View, screen: e.Location).Handle);
        }
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        if (_state.Drag is null)
        {
            return;
        }

        var drawn = _endDrag.Execute(_state);
        Capture = false;
        Changed();
        if (drawn is { } rect)
        {
            RegionDrawn?.Invoke(rect);
        }
    }

    private void Changed()
    {
        Invalidate();
        Edited?.Invoke(sender: this, e: EventArgs.Empty);
    }

    private static Cursor CursorFor(DragHandle handle) => handle switch
    {
        DragHandle.Left or DragHandle.Right => Cursors.SizeWE,
        DragHandle.Top or DragHandle.Bottom => Cursors.SizeNS,
        DragHandle.Move => Cursors.SizeAll,
        DragHandle.NewRegion => Cursors.Cross,
        _ => Cursors.Default,
    };
}
