namespace Beacon.Core.Commands.Level;

/// <summary>
/// Whether the straight line between the middles of two world pixels crosses no solid tile. A line through the corner of
/// four tiles passes unless both tiles beside it are solid.
/// </summary>
public sealed class CheckLineOfSight(FindTileType findTileType)
{
    /// <summary>A tile's size in half pixels, the unit in which a pixel's middle is a whole number.</summary>
    private const int Cell = 2 * TileMap.TileSize;

    public bool Execute(PixelPoint from, PixelPoint to)
    {
        var (startX, startY) = (2 * from.X + 1, 2 * from.Y + 1);
        var (endX, endY) = (2 * to.X + 1, 2 * to.Y + 1);
        var (x, y) = (CellAt(startX), CellAt(startY));
        var (lastX, lastY) = (CellAt(endX), CellAt(endY));
        var (stepX, stepY) = (Math.Sign(endX - startX), Math.Sign(endY - startY));
        long width = Math.Abs(endX - startX);
        long height = Math.Abs(endY - startY);

        while (!IsSolid(x, y))
        {
            if (x == lastX && y == lastY)
            {
                return true;
            }

            // How far along the line each next tile edge is, both scaled by width * height to stay whole.
            var toEdgeX = x == lastX ? long.MaxValue : Math.Abs((x + (stepX > 0 ? 1 : 0)) * Cell - startX) * height;
            var toEdgeY = y == lastY ? long.MaxValue : Math.Abs((y + (stepY > 0 ? 1 : 0)) * Cell - startY) * width;
            if (toEdgeX == toEdgeY && IsSolid(x: x + stepX, y) && IsSolid(x, y: y + stepY))
            {
                return false;
            }

            x += toEdgeX <= toEdgeY ? stepX : 0;
            y += toEdgeY <= toEdgeX ? stepY : 0;
        }

        return false;
    }

    private static int CellAt(int halfPixels) => (int)Math.Floor(halfPixels / (double)Cell);

    private bool IsSolid(int x, int y) => findTileType.Execute(new TileCoordinate(x, y)) == TileType.Solid;
}
