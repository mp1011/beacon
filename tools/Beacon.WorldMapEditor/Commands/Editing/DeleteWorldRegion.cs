namespace Beacon.WorldMapEditor.Commands.Editing;

/// <summary>Removes the selected region. Does nothing during a drag, which holds on to it.</summary>
public sealed class DeleteWorldRegion
{
    public void Execute(EditorState state)
    {
        var index = state.SelectedRegion;
        if (state.Drag is not null || index < 0 || index >= state.Regions.Count)
        {
            return;
        }

        state.Regions.RemoveAt(index);
        state.SelectedRegion = -1;
        state.Dirty = true;
    }
}
