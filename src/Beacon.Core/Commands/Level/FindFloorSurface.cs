namespace Beacon.Core.Commands.Level;

/// <summary>
/// The first floor in one pixel column, from the tile holding the pixel above <c>bottom</c> (a body's box bottom) to
/// <c>rows</c> tiles further down; null for none. A slanted floor there counts even if its line is above
/// <c>bottom</c>, except a slanted platform more than a pixel up, which the body is under. A tile the body is inside,
/// with another solid one on top, is a wall and gives null.
/// </summary>
public sealed class FindFloorSurface(FindTileShape findTileShape)
{
    public FloorSurface? Execute(int x, int bottom, int rows = 1)
    {
        var column = TileMap.TileAt(x);
        var first = TileMap.TileAt(bottom - 1);
        for (var row = first; row <= first + rows; row++)
        {
            var tile = new TileCoordinate(X: column, Y: row);
            var shape = findTileShape.Execute(tile);
            var top = row * TileMap.TileSize;
            if (shape.Type.IsSlantedFloor)
            {
                var y = top + shape.Slant.FloorAt(x - column * TileMap.TileSize);
                if (shape.Type == TileType.SlantFloor || bottom <= y + 1)
                {
                    return new FloorSurface(tile, shape, Y: y);
                }
            }
            else if (shape.Type.HasFlatTop && (bottom <= top || shape.Type != TileType.Platform))
            {
                return row == first && findTileShape.Execute(tile with { Y = row - 1 }).Type.CollidesSolidly
                    ? null
                    : new FloorSurface(tile, shape, Y: top);
            }
        }

        return null;
    }
}
