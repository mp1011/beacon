namespace Beacon.WorldMapEditor.Commands.Editing;

/// <summary>
/// Called on entering Tiles mode, which selects at most one region: keeps the selection of the mode just left (the current
/// <see cref="EditorState.Mode"/>) and drops the other kind's; from another mode a main selection wins. Never marks the
/// document unsaved.
/// </summary>
public sealed class NarrowSelectionToOne
{
    public void Execute(EditorState state)
    {
        var keepSecondary = state.Mode == EditorMode.SecondaryRegions
            || (state.Mode is not (EditorMode.Regions or EditorMode.ObjectPlacement) && state.SelectedRegion < 0);
        if (keepSecondary)
        {
            state.SelectedRegion = -1;
        }
        else
        {
            state.SelectedSecondary = -1;
        }
    }
}
