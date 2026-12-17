namespace Beacon.WorldMapEditor.Commands.Viewing;

/// <summary>
/// The screen rectangle of a Beacon's sprite, at its size in the game against the tiles: its origin is on the centre of
/// the Beacon's tile.
/// </summary>
public sealed class LocateBeaconArt
{
    public RectangleF Execute(WorldView view, TileCoordinate beacon, SpriteFrame frame)
    {
        // The sprite's pixels are world pixels, TileMap.TileSize of them to a tile.
        var pixel = view.Scale / TileMap.TileSize;
        return new RectangleF(
            x: (float)(view.ScreenX(beacon.X + 0.5) - frame.Origin.X * pixel),
            y: (float)(view.ScreenY(beacon.Y + 0.5) - frame.Origin.Y * pixel),
            width: (float)(frame.Region.Width * pixel),
            height: (float)(frame.Region.Height * pixel)
        );
    }
}
