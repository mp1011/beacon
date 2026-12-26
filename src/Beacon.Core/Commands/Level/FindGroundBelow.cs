namespace Beacon.Core.Commands.Level;

/// <summary>
/// The world pixel Y of the top of the first solid, window or platform tile, or of the line of a slanted floor, at or below a point. Everything outside the map's regions is
/// solid, so over a pit this is the bottom of the map.
/// </summary>
public sealed class FindGroundBelow(FindTileShape findTileShape)
{
    public int Execute(PixelPoint point)
    {
        var x = (int)Math.Floor(point.X / (double)TileMap.TileSize);
        var y = (int)Math.Floor(point.Y / (double)TileMap.TileSize);
        while (true)
        {
            var shape = findTileShape.Execute(new TileCoordinate(x, y));
            var top = y * TileMap.TileSize;
            if (shape.Type.HasFlatTop)
            {
                return top;
            }

            // Below a slanted platform's line there is nothing to stand on; inside a slanted floor, its line is the ground.
            var line = top + shape.Slant.FloorAt(point.X - x * TileMap.TileSize);
            if (shape.Type == TileType.SlantFloor || (shape.Type == TileType.SlantFloorPlatform && point.Y <= line))
            {
                return line;
            }

            y++;
        }
    }
}
