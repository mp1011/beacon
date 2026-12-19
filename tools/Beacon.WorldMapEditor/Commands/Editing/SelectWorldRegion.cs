namespace Beacon.WorldMapEditor.Commands.Editing;

/// <summary>Selects the region (of the mode's list) at an index; an index outside the list selects nothing.</summary>
public sealed class SelectWorldRegion(KeepSelectedTileListed keepTile)
{
    public void Execute(EditorState state, int index)
    {
        state.ActiveSelected = index >= 0 && index < state.ActiveRegions.Count ? index : -1;
        keepTile.Execute(state);
    }
}
