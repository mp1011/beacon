namespace Beacon.RegionEditor.Commands.Editing;

/// <summary>Finishes the drag in progress, returning the rectangle dragged out for a new region, if there is one.</summary>
public sealed class EndDrag
{
    public PixelRect? Execute(EditorState state)
    {
        var rect = state.NewRect;
        state.NewRect = null;
        state.Drag = null;
        return rect;
    }
}
