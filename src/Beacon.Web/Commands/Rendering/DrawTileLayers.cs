namespace Beacon.Web.Commands.Rendering;

/// <summary>
/// Draws the tile layers behind the Main Layer, or those in front of it, back to front. Each piece is shaded by the
/// light of the Main Layer tile it covers. Needs an active camera.
/// </summary>
[ExceedsDependencyLimit("Layer placement, sheet textures, and the light shading each need their own collaborator.")]
public sealed class DrawTileLayers(
    TileMap tileMap,
    SpriteTextures textures,
    PlaceLayerTiles placeLayerTiles,
    MeasureTileBrightness measureTileBrightness,
    ShadeColor shadeColor)
{
    public void Execute(bool inFront)
    {
        foreach (var layer in tileMap.Layers.Where(layer => layer.Order > 0 == inFront))
        {
            var texture = textures.ByImage[tileMap.Sheets[layer.Sheet].Image];

            foreach (var (source, destination, lightTile) in placeLayerTiles.Execute(layer))
            {
                Raylib.DrawTexturePro(
                    texture,
                    source: new Rectangle(source.X, source.Y, source.Width, source.Height),
                    dest: new Rectangle(destination.X, destination.Y, destination.Width, destination.Height),
                    origin: Vector2.Zero,
                    rotation: 0f,
                    tint: shadeColor.Execute(color: Color.White, measureTileBrightness.Execute(lightTile))
                );
            }
        }
    }
}
