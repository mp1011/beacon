namespace Beacon.WorldMapEditor.Commands.Editing;

/// <summary>
/// Applies a pick in the region list (a row of <see cref="ListRegionEntries"/>): selects that region and, in Tiles mode,
/// deselects the other kind. A row outside the list selects nothing. Never marks the document unsaved.
/// </summary>
public sealed class PickRegionEntry(ListRegionEntries list, KeepSelectedTileListed keepTile)
{
    public void Execute(EditorState state, int row)
    {
        var entries = list.Execute(state).Entries;
        if (row < 0 || row >= entries.Count)
        {
            state.ActiveSelected = -1;
            keepTile.Execute(state);
            return;
        }

        var entry = entries[row];
        if (entry.Secondary)
        {
            state.SelectedSecondary = entry.Index;
            if (state.Mode == EditorMode.Tiles)
            {
                state.SelectedRegion = -1;
            }
        }
        else
        {
            state.SelectedRegion = entry.Index;
            if (state.Mode == EditorMode.Tiles)
            {
                state.SelectedSecondary = -1;
            }
        }

        keepTile.Execute(state);
    }
}
