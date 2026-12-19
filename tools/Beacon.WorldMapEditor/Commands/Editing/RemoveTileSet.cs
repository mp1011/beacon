namespace Beacon.WorldMapEditor.Commands.Editing;

/// <summary>
/// Drops a tile set from the selected region's list and marks the document unsaved. Returns null when it is dropped, or
/// the reason it is refused, leaving the list alone: a tile in the region uses the set (the message says how many), or it
/// is the region's last set.
/// </summary>
public sealed class RemoveTileSet(CountTileSetUse countUse, KeepSelectedTileListed keepTile)
{
    public string? Execute(EditorState state, string name)
    {
        if (state.ActiveRegion is not { } region || !region.Sets.Contains(name))
        {
            return "The selected region does not list that tile set.";
        }

        if (region.Sets.Count == 1)
        {
            return "A region needs at least one tile set, so the last one cannot be removed.";
        }

        var used = countUse.Execute(state, region, set: name);
        if (used > 0)
        {
            return $"{used} {(used == 1 ? "tile" : "tiles")} in {region.Name} use the tile set {name}.";
        }

        state.ActiveRegions[state.ActiveSelected] = region with { TileSets = [.. region.Sets.Where(set => set != name)] };
        state.Dirty = true;
        keepTile.Execute(state);
        return null;
    }
}
