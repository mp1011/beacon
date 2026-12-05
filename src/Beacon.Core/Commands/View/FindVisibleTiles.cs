namespace Beacon.Core.Commands.View;

/// <summary>The first and last tile (inclusive) that the camera's view overlaps.</summary>
public sealed class FindVisibleTiles(Camera camera)
{
    public (TileCoordinate First, TileCoordinate Last) Execute() =>
        (new TileCoordinate(TileAt(camera.Position.X), TileAt(camera.Position.Y)),
         new TileCoordinate(
             TileAt(camera.Position.X + Camera.ViewWidth - 1),
             TileAt(camera.Position.Y + Camera.ViewHeight - 1)));

    /// <summary>The tile holding a world pixel, rounding down for negative pixels too.</summary>
    private static int TileAt(int pixel) => (int)Math.Floor(pixel / (double)TileMap.TileSize);
}
