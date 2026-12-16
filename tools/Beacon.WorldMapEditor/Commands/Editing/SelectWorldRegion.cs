namespace Beacon.WorldMapEditor.Commands.Editing;

/// <summary>Selects the region at an index; an index outside the list selects nothing.</summary>
public sealed class SelectWorldRegion
{
    public void Execute(EditorState state, int index) =>
        state.SelectedRegion = index >= 0 && index < state.Regions.Count ? index : -1;
}
