namespace Beacon.RegionEditor.Commands.Editing;

/// <summary>Selects the region at an index; an index outside the list selects nothing.</summary>
public sealed class SelectRegion
{
    public void Execute(EditorState state, int index) =>
        state.SelectedIndex = index >= 0 && index < state.Document.Regions.Count ? index : -1;
}
