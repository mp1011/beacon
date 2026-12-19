namespace Beacon.Core.Commands.Level;

/// <summary>
/// The sheet and tile id at a Main Layer coordinate, or null outside every region (which is solid).
/// </summary>
public sealed class FindTileCell(TileMap tileMap)
{
    public (string Sheet, int Id)? Execute(TileCoordinate tile)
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
                    var id = region.Tiles[x, y];
                    return (region.Sheets[TileId.Slot(id)], TileId.Cell(id));
                }
            }
        }

        return null;
    }
}
