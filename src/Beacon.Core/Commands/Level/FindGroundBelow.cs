namespace Beacon.Core.Commands.Level;

/// <summary>
/// The world pixel Y of the top of the first solid, window or platform tile at or below a point. Everything outside the map's regions is
/// solid, so over a pit this is the bottom of the map.
/// </summary>
public sealed class FindGroundBelow(FindTileType findTileType)
{
    public int Execute(PixelPoint point)
    {
        var x = (int)Math.Floor(point.X / (double)TileMap.TileSize);
        var y = (int)Math.Floor(point.Y / (double)TileMap.TileSize);
        while (!findTileType.Execute(new TileCoordinate(x, y)).IsGround)
        {
            y++;
        }

        return y * TileMap.TileSize;
    }
}
