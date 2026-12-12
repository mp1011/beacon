namespace Beacon.Core.Commands.Level;

/// <summary>
/// The tile type at a Main Layer coordinate: id 0 is empty, any other id is looked up in its region's sheet. A
/// coordinate outside every region is solid.
/// </summary>
public sealed class FindTileType(TileMap tileMap, FindTileCell findTileCell)
{
    public TileType Execute(TileCoordinate tile) => findTileCell.Execute(tile) switch
    {
        null => TileType.Solid,
        (_, 0) => TileType.Empty,
        var (sheet, id) => tileMap.Sheets[sheet].Types[id],
    };
}
