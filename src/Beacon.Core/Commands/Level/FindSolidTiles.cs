namespace Beacon.Core.Commands.Level;

/// <summary>Returns the solid tiles overlapping a rectangle in world pixels. Touching an edge is not overlapping.</summary>
public sealed class FindSolidTiles(FindTileType findTileType)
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
                if (findTileType.Execute(coordinate).CollidesSolidly)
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

/// <summary>
/// Leniency for a body whose box already overlapped solid tiles when a move started, because a frame change grew it
/// where there was no room to push it out (see <see cref="Movement.PushOutOfTiles"/>).
/// </summary>
public static class OverlappedTiles
{
    extension(IReadOnlyList<TileCoordinate> overlapped)
    {
        /// <summary>
        /// Whether the tile is in a row the box pokes up into, with more of the box below it: a ceiling, along which the
        /// body may slide past tiles it did not overlap yet.
        /// </summary>
        public bool IsCeiling(TileCoordinate tile, PixelRect start) =>
            overlapped.Any(o => o.Y == tile.Y)
            && tile.Y * TileMap.TileSize <= start.Y
            && (tile.Y + 1) * TileMap.TileSize < start.Y + start.Height;

        /// <summary>
        /// Whether the tile stops the body going sideways: all do but a ceiling, or an overlapped tile that the move leaves behind.
        /// </summary>
        public bool BlocksSideways(TileCoordinate tile, PixelRect start, int direction) =>
            !overlapped.IsCeiling(tile, start)
            && (!overlapped.Contains(tile)
                || direction * ((2 * tile.X + 1) * TileMap.TileSize - (2 * start.X + start.Width)) > 0);
    }
}
