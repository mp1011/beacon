namespace Beacon.WorldMapEditor.Commands.Editing;

/// <summary>Finishes the drag in progress, returning the bounds of a new region drawn where one is allowed.</summary>
public sealed class EndRegionDrag
{
    public Rectangle? Execute(EditorState state)
    {
        var drawn = state.Drag?.Handle == RegionDragHandle.NewRegion && state.Ghost is { Valid: true } ghost
            ? ghost.Bounds
            : (Rectangle?)null;
        state.Drag = null;
        state.Ghost = null;
        return drawn;
    }
}
