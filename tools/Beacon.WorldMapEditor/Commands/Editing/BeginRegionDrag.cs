namespace Beacon.WorldMapEditor.Commands.Editing;

/// <summary>
/// Starts a drag for the left button going down, selecting the region grabbed (or nothing, for a new one). Returns
/// false, changing nothing, when the point is off the world and every region.
/// </summary>
public sealed class BeginRegionDrag(FindRegionHandle findRegionHandle, SelectWorldRegion selectWorldRegion)
{
    public bool Execute(EditorState state, WorldView view, Point screen)
    {
        var (handle, index) = findRegionHandle.Execute(state, view, screen);
        if (handle == RegionDragHandle.None)
        {
            return false;
        }

        selectWorldRegion.Execute(state, index);
        state.Ghost = null;
        state.Drag = new RegionDrag(
            handle,
            Start: index >= 0 ? state.ActiveRegions[index].Bounds : Rectangle.Empty,
            StartScreen: screen,
            StartX: view.WorldX(screen.X),
            StartY: view.WorldY(screen.Y)
        );
        return true;
    }
}
