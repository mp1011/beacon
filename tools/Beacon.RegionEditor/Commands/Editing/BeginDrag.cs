namespace Beacon.RegionEditor.Commands.Editing;

/// <summary>
/// Starts a drag for the mouse going down, selecting the region grabbed (or nothing, for a new one). Returns false,
/// changing nothing, when the point is off the sheet and every region.
/// </summary>
public sealed class BeginDrag(FindDragHandle findDragHandle, SelectRegion selectRegion, ContinueDrag continueDrag)
{
    public bool Execute(EditorState state, SheetView view, Point screen)
    {
        var (handle, index) = findDragHandle.Execute(state, view, screen);
        if (handle == DragHandle.None)
        {
            return false;
        }

        selectRegion.Execute(state, index);
        state.Drag = new DragState(
            handle,
            StartRect: state.Selected?.Rect ?? default,
            StartX: view.SheetX(screen.X),
            StartY: view.SheetY(screen.Y),
            view
        );
        continueDrag.Execute(state, screen);
        return true;
    }
}
