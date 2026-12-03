using Beacon.Core.Models.Level;

namespace Beacon.Core.Commands.Level;

/// <summary>Returns the solid tiles overlapping a rectangle in world pixels. Touching an edge is not overlapping.</summary>
public sealed class FindSolidTiles(TileMap tileMap)
{
    public IReadOnlyList<TileCoordinate> Execute(int left, int top, int width, int height)
    {
        var firstX = TileAt(left);
        var lastX = TileAt(left + width - 1);
        var firstY = TileAt(top);
        var lastY = TileAt(top + height - 1);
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

    // Rounds toward negative infinity, unlike integer division.
    private static int TileAt(int pixel) =>
        (pixel >= 0 ? pixel : pixel - (TileMap.TileSize - 1)) / TileMap.TileSize;
}
