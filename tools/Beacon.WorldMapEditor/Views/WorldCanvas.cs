namespace Beacon.WorldMapEditor.Views;

/// <summary>
/// Shows the world and its regions. Dragging with the left button draws, moves or resizes a region, with the middle or
/// right button pans, and the wheel zooms about the cursor. The view stays fitted to the window until the first pan or
/// zoom.
/// </summary>
[ExceedsDependencyLimit("the canvas wires each action to its own Command; grouping them would be artificial")]
public sealed class WorldCanvas : Panel
{
    private const double WheelZoom = 1.25;

    private readonly EditorState _state;
    private readonly WorldView _view;
    private readonly FitWorldView _fitWorldView;
    private readonly PanView _panView;
    private readonly ZoomView _zoomView;
    private readonly DrawWorldView _drawWorldView;
    private readonly DrawWorldRegions _drawWorldRegions;
    private readonly FindRegionHandle _findRegionHandle;
    private readonly BeginRegionDrag _beginRegionDrag;
    private readonly ContinueRegionDrag _continueRegionDrag;
    private readonly EndRegionDrag _endRegionDrag;
    private Point? _dragFrom;

    public WorldCanvas(
        EditorState state,
        WorldView view,
        FitWorldView fitWorldView,
        PanView panView,
        ZoomView zoomView,
        DrawWorldView drawWorldView,
        DrawWorldRegions drawWorldRegions,
        FindRegionHandle findRegionHandle,
        BeginRegionDrag beginRegionDrag,
        ContinueRegionDrag continueRegionDrag,
        EndRegionDrag endRegionDrag)
    {
        _state = state;
        _view = view;
        _fitWorldView = fitWorldView;
        _panView = panView;
        _zoomView = zoomView;
        _drawWorldView = drawWorldView;
        _drawWorldRegions = drawWorldRegions;
        _findRegionHandle = findRegionHandle;
        _beginRegionDrag = beginRegionDrag;
        _continueRegionDrag = continueRegionDrag;
        _endRegionDrag = endRegionDrag;
        DoubleBuffered = true;
        ResizeRedraw = true;
        Dock = DockStyle.Fill;
        BackColor = DrawWorldView.BackgroundColor;
    }

    /// <summary>Raised when the cursor or the view under it moved.</summary>
    public event EventHandler? Moved;

    /// <summary>Raised when a left drag changed the selection, a region or the ghost.</summary>
    public event EventHandler? Edited;

    /// <summary>Raised when a new region has been drawn out and needs a name.</summary>
    public event Action<Rectangle>? RegionDrawn;

    /// <summary>Where the cursor is over the canvas, or null.</summary>
    public Point? Pointer { get; private set; }

    public void Pan(int dx, int dy)
    {
        _panView.Execute(_view, dx, dy);
        Changed();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        if (_state.World is not { } world)
        {
            return;
        }

        if (_view.Fitted)
        {
            _fitWorldView.Execute(_view, canvas: ClientSize, world);
        }

        _drawWorldView.Execute(e.Graphics, canvas: ClientSize, world, _view);
        _drawWorldRegions.Execute(e.Graphics, _state, _view);
    }

    protected override void OnResize(EventArgs eventargs)
    {
        base.OnResize(eventargs);
        if (_state.World is not { } world || ClientSize.Width == 0 || ClientSize.Height == 0)
        {
            return;
        }

        if (_view.Fitted)
        {
            _fitWorldView.Execute(_view, canvas: ClientSize, world);
        }
        else
        {
            // A larger window raises the smallest zoom.
            _zoomView.Execute(
                _view,
                canvas: ClientSize,
                world,
                anchor: new Point(x: ClientSize.Width / 2, y: ClientSize.Height / 2),
                factor: 1
            );
        }

        Changed();
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        base.OnMouseEnter(e);
        Focus();
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        Pointer = null;
        Changed();
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (e.Button is MouseButtons.Middle or MouseButtons.Right)
        {
            _dragFrom = e.Location;
            Cursor = Cursors.SizeAll;
        }
        else if (e.Button == MouseButtons.Left && _beginRegionDrag.Execute(_state, _view, screen: e.Location))
        {
            RegionsChanged();
        }
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        Pointer = e.Location;
        if (_dragFrom is { } from)
        {
            _dragFrom = e.Location;
            Pan(dx: e.X - from.X, dy: e.Y - from.Y);
        }
        else
        {
            Moved?.Invoke(sender: this, e: EventArgs.Empty);
        }

        if (_state.Drag is not null)
        {
            _continueRegionDrag.Execute(_state, _view, screen: e.Location);
            RegionsChanged();
        }
        else if (_dragFrom is null)
        {
            Cursor = CursorFor(_findRegionHandle.Execute(_state, _view, screen: e.Location).Handle);
        }
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        if (e.Button is MouseButtons.Middle or MouseButtons.Right)
        {
            _dragFrom = null;
            Cursor = Cursors.Default;
        }
        else if (e.Button == MouseButtons.Left && _state.Drag is not null)
        {
            var drawn = _endRegionDrag.Execute(_state);
            RegionsChanged();
            if (drawn is { } bounds)
            {
                RegionDrawn?.Invoke(bounds);
            }
        }
    }

    /// <summary>A drag whose button release never arrives, such as after switching windows, is abandoned.</summary>
    protected override void OnMouseCaptureChanged(EventArgs e)
    {
        base.OnMouseCaptureChanged(e);
        if (!Capture && _state.Drag is not null && !MouseButtons.HasFlag(MouseButtons.Left))
        {
            _endRegionDrag.Execute(_state);
            RegionsChanged();
        }
    }

    protected override void OnMouseWheel(MouseEventArgs e)
    {
        base.OnMouseWheel(e);
        if (_state.World is { } world)
        {
            _zoomView.Execute(
                _view,
                canvas: ClientSize,
                world,
                anchor: e.Location,
                factor: Math.Pow(x: WheelZoom, y: e.Delta / (double)SystemInformation.MouseWheelScrollDelta)
            );
            Changed();
        }
    }

    private static Cursor CursorFor(RegionDragHandle handle) => handle switch
    {
        RegionDragHandle.TopLeft or RegionDragHandle.BottomRight => Cursors.SizeNWSE,
        RegionDragHandle.TopRight or RegionDragHandle.BottomLeft => Cursors.SizeNESW,
        RegionDragHandle.Move => Cursors.SizeAll,
        RegionDragHandle.NewRegion => Cursors.Cross,
        _ => Cursors.Default,
    };

    private void RegionsChanged()
    {
        Invalidate();
        Edited?.Invoke(sender: this, e: EventArgs.Empty);
    }

    private void Changed()
    {
        Invalidate();
        Moved?.Invoke(sender: this, e: EventArgs.Empty);
    }
}
