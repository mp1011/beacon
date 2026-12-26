namespace Beacon.Core.Commands.Level;

/// <summary>The type and slant at a Main Layer coordinate. As in <see cref="FindTileType"/>, outside every region is solid.</summary>
public sealed class FindTileShape(TileMap tileMap, FindTileCell findTileCell)
{
    public TileShape Execute(TileCoordinate tile) => findTileCell.Execute(tile) switch
    {
        null => new TileShape(TileType.Solid),
        (_, 0) => new TileShape(TileType.Empty),
        var (sheet, id) => tileMap.Sheets[sheet].ShapeOf(id),
    };
}
