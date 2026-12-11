namespace Beacon.Core.Commands.Level;

/// <summary>The tile at a Main Layer coordinate. A coordinate outside every region is solid.</summary>
public sealed class FindTileType(TileMap tileMap)
{
    public TileType Execute(TileCoordinate tile)
    {
        var cell = new TileCoordinate(X: tile.X >> TileMap.CellShift, Y: tile.Y >> TileMap.CellShift);
        if (tileMap.RegionsByCell.TryGetValue(key: cell, value: out var regions))
        {
            foreach (var region in regions)
            {
                // Unsigned compares fold the below-origin check into the size check; long avoids overflow at the edges.
                var x = (ulong)((long)tile.X - region.Origin.X);
                var y = (ulong)((long)tile.Y - region.Origin.Y);
                if (x < (ulong)region.Width && y < (ulong)region.Height)
                {
                    return region.Tiles[x, y];
                }
            }
        }

        return TileType.Solid;
    }
}
