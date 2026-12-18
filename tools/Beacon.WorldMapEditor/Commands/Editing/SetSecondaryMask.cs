namespace Beacon.WorldMapEditor.Commands.Editing;

/// <summary>
/// Masks or unmasks a tile of a Secondary Region, keeping the unsaved-changes flag. Does nothing for an unknown region, a
/// tile outside the region's bounds or one already in that state. A region with no masked tile keeps no entry.
/// </summary>
public sealed class SetSecondaryMask
{
    public void Execute(EditorState state, string region, TileCoordinate tile, bool masked)
    {
        var found = state.SecondaryRegions.FirstOrDefault(candidate => candidate.Name == region);
        if (found is null || !found.Bounds.Contains(x: tile.X, y: tile.Y))
        {
            return;
        }

        state.SecondaryMasks.TryGetValue(key: region, value: out var tiles);
        if ((tiles?.Contains(tile) ?? false) == masked)
        {
            return;
        }

        if (masked)
        {
            if (tiles is null)
            {
                tiles = [];
                state.SecondaryMasks[region] = tiles;
            }

            tiles.Add(tile);
        }
        else
        {
            tiles!.Remove(tile);
            if (tiles.Count == 0)
            {
                state.SecondaryMasks.Remove(region);
            }
        }

        state.Dirty = true;
    }
}
