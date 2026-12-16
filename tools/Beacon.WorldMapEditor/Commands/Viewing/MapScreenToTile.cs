namespace Beacon.WorldMapEditor.Commands.Viewing;

/// <summary>The tile under a screen point, or null outside the world.</summary>
public sealed class MapScreenToTile
{
    public TileCoordinate? Execute(WorldView view, WorldTiles world, Point screen)
    {
        var x = (int)Math.Floor(view.WorldX(screen.X));
        var y = (int)Math.Floor(view.WorldY(screen.Y));
        return x >= 0 && x < world.Width && y >= world.TopY && y < world.BottomY ? new TileCoordinate(x, y) : null;
    }
}
