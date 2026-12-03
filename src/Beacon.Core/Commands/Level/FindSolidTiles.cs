using Beacon.Core.Models.Level;

namespace Beacon.Core.Commands.Level;

/// <summary>Returns the solid tiles overlapping a rectangle in world pixels. Touching an edge is not overlapping.</summary>
public sealed class FindSolidTiles(TileMap tileMap)
{
    public IReadOnlyList<TileCoordinate> Execute(float left, float top, float width, float height)
    {
        var firstX = (int)MathF.Floor(left / TileMap.TileSize);
        var lastX = (int)MathF.Ceiling((left + width) / TileMap.TileSize) - 1;
        var firstY = (int)MathF.Floor(top / TileMap.TileSize);
        var lastY = (int)MathF.Ceiling((top + height) / TileMap.TileSize) - 1;
        var found = new List<TileCoordinate>();

        for (var y = firstY; y <= lastY; y++)
        {
            for (var x = firstX; x <= lastX; x++)
            {
                var coordinate = new TileCoordinate(x, y);
                if (tileMap.Tiles.GetValueOrDefault(coordinate) == TileType.Solid)
                {
                    found.Add(coordinate);
                }
            }
        }

        return found;
    }
}
