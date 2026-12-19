namespace Beacon.WorldMapEditor.Commands.Editing;

/// <summary>
/// Lists a tile set of the catalog last in the selected region, main or secondary, and marks the document unsaved.
/// Returns false, changing nothing, for no selected region, a set that is not in the catalog or one already listed, and
/// when the region lists as many sets as a tile number has slots.
/// </summary>
public sealed class AddTileSet
{
    public bool Execute(EditorState state, string name)
    {
        if (state.ActiveRegion is not { } region
            || !state.TileSetNames.Contains(name)
            || region.Sets.Contains(name)
            || region.Sets.Count >= TileId.MaxSlots)
        {
            return false;
        }

        state.ActiveRegions[state.ActiveSelected] = region with { TileSets = [.. region.Sets, name] };
        state.Dirty = true;
        return true;
    }
}
