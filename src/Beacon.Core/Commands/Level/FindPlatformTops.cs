namespace Beacon.Core.Commands.Level;

/// <summary>
/// The platform tiles, in a horizontal span of pixels, whose top edge is at or below <c>fromY</c> and above
/// <c>toY</c>: the ones a box bottom moving from the first to the second lands on.
/// </summary>
public sealed class FindPlatformTops(FindTileType findTileType)
{
    public IReadOnlyList<TileCoordinate> Execute(int left, int width, int fromY, int toY)
    {
        var found = new List<TileCoordinate>();
        var lastX = TileAt(left + width - 1);

        // The first tile row whose top edge is at or below fromY.
        for (var y = TileAt(fromY + TileMap.TileSize - 1); y * TileMap.TileSize < toY; y++)
        {
            for (var x = TileAt(left); x <= lastX; x++)
            {
                var coordinate = new TileCoordinate(x, y);
                if (findTileType.Execute(coordinate) == TileType.Platform)
                {
                    found.Add(coordinate);
                }
            }
        }

        return found;
    }

    // Rounds toward negative infinity, unlike integer division.
    private static int TileAt(int pixel) => (int)Math.Floor(pixel / (double)TileMap.TileSize);
}
