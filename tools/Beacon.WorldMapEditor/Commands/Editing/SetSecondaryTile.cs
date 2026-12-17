namespace Beacon.WorldMapEditor.Commands.Editing;

/// <summary>
/// Puts a tile into a Secondary Region's own tiles (id 0 empties it), keeping the unsaved-changes flag. Does nothing for an
/// unknown region, a tile outside the region's bounds or one that already holds the id.
/// </summary>
public sealed class SetSecondaryTile
{
    public void Execute(EditorState state, string region, TileCoordinate tile, int id)
    {
        var found = state.SecondaryRegions.FirstOrDefault(candidate => candidate.Name == region);
        if (found is null || !found.Bounds.Contains(x: tile.X, y: tile.Y))
        {
            return;
        }

        state.SecondaryTiles.TryGetValue(key: region, value: out var tiles);
        var current = tiles is not null && tiles.TryGetValue(key: tile, value: out var held) ? held : 0;
        if (current == id)
        {
            return;
        }

        if (tiles is null)
        {
            tiles = [];
            state.SecondaryTiles[region] = tiles;
        }

        if (id == 0)
        {
            tiles.Remove(tile);
        }
        else
        {
            tiles[tile] = id;
        }

        state.Dirty = true;
    }
}
