namespace Beacon.WorldMapEditor.Commands.Editing;

/// <summary>Removes the selected region. Does nothing during a drag, which holds on to it.</summary>
public sealed class DeleteWorldRegion
{
    public void Execute(EditorState state)
    {
        var index = state.ActiveSelected;
        if (state.Drag is not null || index < 0 || index >= state.ActiveRegions.Count)
        {
            return;
        }

        var name = state.ActiveRegions[index].Name;
        if (state.Mode == EditorMode.SecondaryRegions)
        {
            state.SecondaryTiles.Remove(name);
            state.SecondaryMasks.Remove(name);
            if (state.DrawTarget == name)
            {
                state.DrawTarget = null;
            }
        }

        state.ActiveRegions.RemoveAt(index);
        state.ActiveSelected = -1;
        state.Dirty = true;
    }
}
