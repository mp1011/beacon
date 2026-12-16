namespace Beacon.WorldMapEditor.Commands.Files;

/// <summary>
/// Lays saved tile maps over the generated world, so that what differs is shown and counted as drawn. The state still
/// has no unsaved changes.
/// </summary>
public sealed class ApplyRegionTileMaps(SetWorldTile setTile)
{
    public void Execute(EditorState state, IReadOnlyList<TileRegion> maps)
    {
        var dirty = state.Dirty;
        foreach (var map in maps)
        {
            for (var x = 0; x < map.Width; x++)
            {
                for (var y = 0; y < map.Height; y++)
                {
                    var tile = new TileCoordinate(X: map.Origin.X + x, Y: map.Origin.Y + y);
                    setTile.Execute(state, tile, id: map.Tiles[x, y]);
                }
            }
        }

        state.Dirty = dirty;
    }
}
