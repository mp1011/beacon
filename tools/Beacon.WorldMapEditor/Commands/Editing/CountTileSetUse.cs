namespace Beacon.WorldMapEditor.Commands.Editing;

/// <summary>
/// How many tiles inside a region's bounds are of a tile set: for a main region the tiles of the world there that are not
/// empty, for a Secondary Region the tiles drawn in it. Tiles of the set outside the bounds do not count.
/// </summary>
public sealed class CountTileSetUse
{
    public int Execute(EditorState state, WorldRegion region, string set)
    {
        var slot = state.TileSetNames.IndexOf(set);
        if (slot < 0)
        {
            return 0;
        }

        if (region.Layer is not null)
        {
            return state.SecondaryTiles.TryGetValue(key: region.Name, value: out var own)
                ? own.Count(tile => region.Bounds.Contains(x: tile.Key.X, y: tile.Key.Y)
                    && tile.Value != 0 && TileId.Slot(tile.Value) == slot)
                : 0;
        }

        if (state.World is not { } world)
        {
            return 0;
        }

        var count = 0;
        for (var y = Math.Max(region.Bounds.Top, world.TopY); y < Math.Min(region.Bounds.Bottom, world.BottomY); y++)
        {
            for (var x = Math.Max(region.Bounds.Left, 0); x < Math.Min(region.Bounds.Right, world.Width); x++)
            {
                var number = world.At(x, y);
                if (number != WorldTiles.Empty && TileId.Slot(number) == slot)
                {
                    count++;
                }
            }
        }

        return count;
    }
}
