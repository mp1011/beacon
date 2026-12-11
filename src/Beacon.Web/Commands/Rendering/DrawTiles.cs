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
    private static readonly Color SolidFill = new(r: 45, g: 125, b: 240, a: 255);
    private static readonly Color SolidOutline = new(r: 135, g: 195, b: 255, a: 255);
    private static readonly Color EmptyFill = new(r: 110, g: 140, b: 110, a: 255);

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
                    Raylib.DrawRectangle(
                        posX: left,
                        posY: top,
                        width: TileMap.TileSize,
                        height: TileMap.TileSize,
                        shadeColor.Execute(color: SolidFill, brightness)
                    );
                    Raylib.DrawRectangleLines(
                        posX: left,
                        posY: top,
                        width: TileMap.TileSize,
                        height: TileMap.TileSize,
                        shadeColor.Execute(color: SolidOutline, brightness)
                    );
                }
                else
                {
                    Raylib.DrawRectangle(
                        posX: left,
                        posY: top,
                        width: TileMap.TileSize,
                        height: TileMap.TileSize,
                        shadeColor.Execute(color: EmptyFill, brightness)
                    );
                }
            }
        }
    }
}
