namespace Beacon.WorldMapEditor.Commands.Viewing;

/// <summary>
/// The screen rectangle of one part of a Beacon's art, at its size and place in the game against the tiles.
/// </summary>
public sealed class LocateBeaconArt
{
    public RectangleF Execute(WorldView view, TileCoordinate beacon, BeaconArtPart part)
    {
        // The sprite's pixels are world pixels, TileMap.TileSize of them to a tile.
        var pixel = view.Scale / TileMap.TileSize;
        var frame = part.Frame;
        return new RectangleF(
            x: (float)(view.ScreenX(beacon.X + 0.5) + (part.FromTileCentre.X - frame.Origin.X) * pixel),
            y: (float)(view.ScreenY(beacon.Y + 0.5) + (part.FromTileCentre.Y - frame.Origin.Y) * pixel),
            width: (float)(frame.Region.Width * pixel),
            height: (float)(frame.Region.Height * pixel)
        );
    }
}
