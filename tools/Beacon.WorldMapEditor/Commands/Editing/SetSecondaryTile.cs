namespace Beacon.WorldMapEditor.Commands.Editing;

/// <summary>
/// Puts a tile into a Secondary Region's own tiles (id 0 empties it), keeping the unsaved-changes flag. Does nothing for an
/// unknown region, a tile outside the region's bounds, one that already holds the id, or a new tile that would stretch the
/// rectangle around the region's tiles past <see cref="TileRegion.MaxSize"/> on a side.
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

        if (id != 0 && current == 0 && tiles is not null && TooWide(tiles.Keys.Append(tile)))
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

    private static bool TooWide(IEnumerable<TileCoordinate> tiles)
    {
        var painted = WriteSecondaryRegion.Enclose(tiles);
        return painted.Width > TileRegion.MaxSize || painted.Height > TileRegion.MaxSize;
    }
}
