namespace Beacon.Core.Commands.Level;

/// <summary>
/// Whether a slanted tile is in, or within two tiles above or below, a rectangle in world pixels. Where none is, tiles
/// are plain boxes and none of the slant rules matter.
/// </summary>
public sealed class IsNearSlant(FindTileShape findTileShape)
{
    private const int Rows = 2;

    public bool Execute(PixelRect area)
    {
        var lastX = TileMap.TileAt(area.X + area.Width);
        var lastY = TileMap.TileAt(area.Y + area.Height) + Rows;
        for (var y = TileMap.TileAt(area.Y) - Rows; y <= lastY; y++)
        {
            for (var x = TileMap.TileAt(area.X - 1); x <= lastX; x++)
            {
                if (findTileShape.Execute(new TileCoordinate(x, y)).Type.IsSlanted)
                {
                    return true;
                }
            }
        }

        return false;
    }
}
