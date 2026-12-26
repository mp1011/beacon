namespace Beacon.WorldMapEditor.Views;

/// <summary>
/// Shows the world, its regions and, in Beacons and Tiles modes, its Beacons. In Beacons mode the left button drags a Beacon and the
/// right button pans. In Regions mode dragging with the left button draws, moves or resizes a region and
/// with the right button pans; in Tiles mode the left button draws the selected tile and the right erases; while a Secondary Region's mask is edited the left button masks tiles and the right unmasks them. In all the middle
/// button pans and the wheel zooms about the cursor. In Object Placement mode the enemies show, the left button selects and drags one and the right button pans. In View Light Levels mode every button pans and nothing is edited. The view stays fitted to the window until the first pan or zoom.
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
    private readonly PaintTiles _paintTiles;
    private readonly AddUsedTileSets _addUsedTileSets;
    private readonly DrawSecondaryTiles _drawSecondaryTiles;
    private readonly DrawSecondaryMask _drawSecondaryMask;
    private readonly DrawMainLayerFade _drawMainLayerFade;
    private readonly DrawWorldBeacons _drawWorldBeacons;
    private readonly AddWorldBeacon _addWorldBeacon;
    private readonly FindWorldBeacon _findWorldBeacon;
    private readonly BeginBeaconDrag _beginBeaconDrag;
    private readonly ContinueBeaconDrag _continueBeaconDrag;
    private readonly DrawScreenOutline _drawScreenOutline;
    private readonly DrawBrokenSlants _drawBrokenSlants;
    private readonly SelectWorldBeacon _selectWorldBeacon;
    private readonly DrawWorldEnemies _drawWorldEnemies;
    private readonly AddWorldEnemy _addWorldEnemy;
    private readonly FindWorldEnemy _findWorldEnemy;
    private readonly BeginEnemyDrag _beginEnemyDrag;
    private readonly ContinueEnemyDrag _continueEnemyDrag;
    private readonly EndEnemyDrag _endEnemyDrag;
    private readonly CenterViewOnRegion _centerViewOnRegion;
    private Point? _dragFrom;

    /// <summary>The button drawing or erasing tiles, or <see cref="MouseButtons.None"/>.</summary>
    private MouseButtons _stroke;
    private TileCoordinate? _strokeTile;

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
        EndRegionDrag endRegionDrag,
        PaintTiles paintTiles,
        AddUsedTileSets addUsedTileSets,
        DrawSecondaryTiles drawSecondaryTiles,
        DrawSecondaryMask drawSecondaryMask,
        DrawMainLayerFade drawMainLayerFade,
        DrawWorldBeacons drawWorldBeacons,
        AddWorldBeacon addWorldBeacon,
        FindWorldBeacon findWorldBeacon,
        BeginBeaconDrag beginBeaconDrag,
        ContinueBeaconDrag continueBeaconDrag,
        DrawScreenOutline drawScreenOutline,
        DrawBrokenSlants drawBrokenSlants,
        SelectWorldBeacon selectWorldBeacon,
        DrawWorldEnemies drawWorldEnemies,
        AddWorldEnemy addWorldEnemy,
        FindWorldEnemy findWorldEnemy,
        BeginEnemyDrag beginEnemyDrag,
        ContinueEnemyDrag continueEnemyDrag,
        EndEnemyDrag endEnemyDrag,
        CenterViewOnRegion centerViewOnRegion)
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
        _paintTiles = paintTiles;
        _addUsedTileSets = addUsedTileSets;
        _drawSecondaryTiles = drawSecondaryTiles;
        _drawSecondaryMask = drawSecondaryMask;
        _drawMainLayerFade = drawMainLayerFade;
        _drawWorldBeacons = drawWorldBeacons;
        _addWorldBeacon = addWorldBeacon;
        _findWorldBeacon = findWorldBeacon;
        _beginBeaconDrag = beginBeaconDrag;
        _continueBeaconDrag = continueBeaconDrag;
        _drawScreenOutline = drawScreenOutline;
        _drawBrokenSlants = drawBrokenSlants;
        _selectWorldBeacon = selectWorldBeacon;
        _drawWorldEnemies = drawWorldEnemies;
        _addWorldEnemy = addWorldEnemy;
        _findWorldEnemy = findWorldEnemy;
        _beginEnemyDrag = beginEnemyDrag;
        _continueEnemyDrag = continueEnemyDrag;
        _endEnemyDrag = endEnemyDrag;
        _centerViewOnRegion = centerViewOnRegion;
        DoubleBuffered = true;
        ResizeRedraw = true;
        Dock = DockStyle.Fill;
        BackColor = DrawWorldView.BackgroundColor;
    }

    /// <summary>Raised when the cursor or the view under it moved.</summary>
    public event EventHandler? Moved;

    /// <summary>Raised when a drag changed the selection, a region, the ghost, a Beacon, an enemy or the tiles.</summary>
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

    /// <summary>Adds a Beacon at the centre of what is shown.</summary>
    public void AddBeacon()
    {
        _addWorldBeacon.Execute(_state, _view, canvas: ClientSize);
        MapEdited();
    }

    /// <summary>Selects a Beacon and looks at it.</summary>
    public void SelectBeacon(int index)
    {
        _selectWorldBeacon.Execute(_state, _view, canvas: ClientSize, index);
        Changed();
    }

    /// <summary>Adds an enemy at the centre of what is shown.</summary>
    public void AddEnemy(string type)
    {
        _addWorldEnemy.Execute(_state, _view, canvas: ClientSize, type);
        MapEdited();
    }

    /// <summary>Looks at the selected region, in the mode that does so.</summary>
    public void ShowPickedRegion()
    {
        _centerViewOnRegion.Execute(_state, _view, canvas: ClientSize);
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

        _drawWorldView.Execute(e.Graphics, canvas: ClientSize, _state, _view);
        _drawMainLayerFade.Execute(e.Graphics, canvas: ClientSize, _state);
        _drawSecondaryTiles.Execute(e.Graphics, canvas: ClientSize, _state, _view);
        _drawSecondaryMask.Execute(e.Graphics, canvas: ClientSize, _state, _view);
        _drawWorldRegions.Execute(e.Graphics, _state, _view);
        _drawWorldBeacons.Execute(e.Graphics, _state, _view);
        _drawWorldEnemies.Execute(e.Graphics, _state, _view);
        _drawBrokenSlants.Execute(e.Graphics, _state, _view);
        _drawScreenOutline.Execute(e.Graphics, canvas: ClientSize, _view);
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
        var tiles = _state.Mode == EditorMode.Tiles || _state.MaskRegion is not null;
        var viewOnly = _state.Mode == EditorMode.ViewLightLevels;
        if (viewOnly && e.Button is MouseButtons.Left or MouseButtons.Middle or MouseButtons.Right)
        {
            _dragFrom = e.Location;
            Cursor = Cursors.SizeAll;
        }
        else if (tiles && e.Button is MouseButtons.Left or MouseButtons.Right)
        {
            _stroke = e.Button;
            _strokeTile = null;
            PaintAt(e.Location);
        }
        else if (e.Button is MouseButtons.Middle or MouseButtons.Right)
        {
            _dragFrom = e.Location;
            Cursor = Cursors.SizeAll;
        }
        else if (_state.Mode == EditorMode.Beacons)
        {
            if (e.Button == MouseButtons.Left && _beginBeaconDrag.Execute(_state, _view, screen: e.Location))
            {
                MapEdited();
            }
        }
        else if (_state.Mode == EditorMode.ObjectPlacement)
        {
            if (e.Button == MouseButtons.Left)
            {
                // Delete is for this enemy now, not for the region of a list that still has focus.
                Focus();
                _beginEnemyDrag.Execute(_state, _view, screen: e.Location);
                MapEdited();
            }
        }
        else if (!tiles && e.Button == MouseButtons.Left && _beginRegionDrag.Execute(_state, _view, screen: e.Location))
        {
            MapEdited();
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

        if (_stroke != MouseButtons.None)
        {
            PaintAt(e.Location);
        }
        else if (_state.Mode == EditorMode.Tiles || _state.MaskRegion is not null)
        {
            if (_dragFrom is null)
            {
                Cursor = Cursors.Cross;
            }
        }
        else if (_state.BeaconDrag is not null)
        {
            _continueBeaconDrag.Execute(_state, _view, screen: e.Location);
            MapEdited();
        }
        else if (_state.Mode == EditorMode.Beacons)
        {
            if (_dragFrom is null)
            {
                var over = _findWorldBeacon.Execute(_state, _view, screen: e.Location) >= 0;
                Cursor = over ? Cursors.SizeAll : Cursors.Default;
            }
        }
        else if (_state.EnemyDrag is not null)
        {
            _continueEnemyDrag.Execute(_state, _view, screen: e.Location);
            MapEdited();
        }
        else if (_state.Mode == EditorMode.ObjectPlacement)
        {
            if (_dragFrom is null)
            {
                var over = _findWorldEnemy.Execute(_state, _view, screen: e.Location) >= 0;
                Cursor = over ? Cursors.SizeAll : Cursors.Default;
            }
        }
        else if (_state.Mode == EditorMode.ViewLightLevels)
        {
            // Nothing to grab.
        }
        else if (_state.Drag is not null)
        {
            _continueRegionDrag.Execute(_state, _view, screen: e.Location);
            MapEdited();
        }
        else if (_dragFrom is null)
        {
            Cursor = CursorFor(_findRegionHandle.Execute(_state, _view, screen: e.Location).Handle);
        }
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        if (e.Button == _stroke)
        {
            _stroke = MouseButtons.None;
            // Erasing to water in a region that does not list tiles brings tiles in.
            _addUsedTileSets.Execute(_state);
            MapEdited();
        }
        else if (e.Button == MouseButtons.Middle
            || (e.Button is MouseButtons.Left or MouseButtons.Right && _dragFrom is not null))
        {
            _dragFrom = null;
            Cursor = Cursors.Default;
        }
        else if (e.Button == MouseButtons.Left && _state.BeaconDrag is not null)
        {
            _state.BeaconDrag = null;
            MapEdited();
        }
        else if (e.Button == MouseButtons.Left && _state.EnemyDrag is not null)
        {
            _endEnemyDrag.Execute(_state);
            MapEdited();
        }
        else if (e.Button == MouseButtons.Left && _state.Drag is not null)
        {
            var drawn = _endRegionDrag.Execute(_state);
            MapEdited();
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
        if (!Capture && (MouseButtons & _stroke) == MouseButtons.None)
        {
            _stroke = MouseButtons.None;
        }

        if (!Capture && !MouseButtons.HasFlag(MouseButtons.Left))
        {
            _state.BeaconDrag = null;
            if (_state.EnemyDrag is not null)
            {
                // Released while panning or over another window: the enemy stays where it was dragged, so it is dropped there.
                _endEnemyDrag.Execute(_state);
                MapEdited();
            }
        }

        if (!Capture && _state.Drag is not null && !MouseButtons.HasFlag(MouseButtons.Left))
        {
            _endRegionDrag.Execute(_state);
            MapEdited();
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

    private void PaintAt(Point screen)
    {
        _strokeTile = _paintTiles.Execute(
            _state,
            _view,
            screen,
            previous: _strokeTile,
            erase: _stroke == MouseButtons.Right
        );
        MapEdited();
    }

    private void MapEdited()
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
