namespace Beacon.Web.Commands.Rendering;

/// <summary>
/// Draws the tiles the camera sees, shaded by its light, in two passes so the Beacon can sit between them: the empty
/// tiles (a desaturated green, unless a layer behind has to show through them), then the solid ones (from their sheet,
/// and the outside of the level as blue tiles with a lighter outline). Needs an active camera.
/// </summary>
[ExceedsDependencyLimit("Tile lookup, sheet textures, and the light shading each need their own collaborator.")]
public sealed class DrawTiles(
    FindTileCell findTileCell,
    TileMap tileMap,
    SpriteTextures textures,
    FindVisibleTiles findVisibleTiles,
    MeasureTileBrightness measureTileBrightness,
    ShadeColor shadeColor)
{
    private static readonly Color SolidFill = new(r: 45, g: 125, b: 240, a: 255);
    private static readonly Color SolidOutline = new(r: 135, g: 195, b: 255, a: 255);
    private static readonly Color EmptyFill = new(r: 110, g: 140, b: 110, a: 255);

    public void Execute(bool solid)
    {
        var (first, last) = findVisibleTiles.Execute();

        for (var y = first.Y; y <= last.Y; y++)
        {
            for (var x = first.X; x <= last.X; x++)
            {
                var tile = new TileCoordinate(x, y);
                var left = x * TileMap.TileSize;
                var top = y * TileMap.TileSize;

                var cell = findTileCell.Execute(tile);

                // An empty tile is a cell of id 0; the rest, including the outside of the level (no cell), is solid.
                var isSolid = cell is not { Id: 0 };
                if (isSolid != solid)
                {
                    continue;
                }

                var brightness = measureTileBrightness.Execute(tile);

                if (cell is { Id: not 0 } filled)
                {
                    var sheet = tileMap.Sheets[filled.Sheet];
                    var source = sheet.SourceRegion(filled.Id);
                    Raylib.DrawTexturePro(
                        textures.ByImage[sheet.Image],
                        source: new Rectangle(source.X, source.Y, source.Width, source.Height),
                        dest: new Rectangle(x: left, y: top, width: TileMap.TileSize, height: TileMap.TileSize),
                        origin: Vector2.Zero,
                        rotation: 0f,
                        tint: shadeColor.Execute(color: Color.White, brightness)
                    );
                }
                else if (cell is null)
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
                else if (!tileMap.HasLayersBehind)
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
