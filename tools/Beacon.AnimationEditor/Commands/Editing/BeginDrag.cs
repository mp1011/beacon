namespace Beacon.AnimationEditor.Commands.Editing;

/// <summary>
/// Starts a drag on the handle under the mouse and applies it at once (so an Origin click moves the origin). Returns
/// false, starting nothing, when there is no handle there.
/// </summary>
public sealed class BeginDrag(FindDragHandle findDragHandle, ContinueDrag continueDrag)
{
    public bool Execute(EditorState state, FrameView view, Point screen)
    {
        var handle = findDragHandle.Execute(state, view, screen);
        if (handle == DragHandle.None)
        {
            return false;
        }

        state.Drag = new DragState(
            handle,
            StartFrame: state.Frames[state.FrameIndex],
            StartX: view.SheetX(screen.X),
            StartY: view.SheetY(screen.Y),
            view
        );
        continueDrag.Execute(state, screen);
        return true;
    }
}
