namespace Beacon.Web.Commands.Rendering;

/// <summary>
/// Draws every tile the camera sees, shaded by its light: solid tiles blue with a lighter outline, empty tiles a
/// desaturated green. Needs an active camera.
/// </summary>
public sealed class DrawTiles(
    FindTileType findTileType,
    FindVisibleTiles findVisibleTiles,
    MeasureTileBrightness measureTileBrightness,
    ShadeColor shadeColor)
{
    private static readonly Color SolidFill = new(45, 125, 240, 255);
    private static readonly Color SolidOutline = new(135, 195, 255, 255);
    private static readonly Color EmptyFill = new(110, 140, 110, 255);

    public void Execute()
    {
        var (first, last) = findVisibleTiles.Execute();

        for (var y = first.Y; y <= last.Y; y++)
        {
            for (var x = first.X; x <= last.X; x++)
            {
                var tile = new TileCoordinate(x, y);
                var brightness = measureTileBrightness.Execute(tile);
                var left = x * TileMap.TileSize;
                var top = y * TileMap.TileSize;

                if (findTileType.Execute(tile) == TileType.Solid)
                {
                    Raylib.DrawRectangle(left, top, TileMap.TileSize, TileMap.TileSize, shadeColor.Execute(SolidFill, brightness));
                    Raylib.DrawRectangleLines(left, top, TileMap.TileSize, TileMap.TileSize, shadeColor.Execute(SolidOutline, brightness));
                }
                else
                {
                    Raylib.DrawRectangle(left, top, TileMap.TileSize, TileMap.TileSize, shadeColor.Execute(EmptyFill, brightness));
                }
            }
        }
    }
}
