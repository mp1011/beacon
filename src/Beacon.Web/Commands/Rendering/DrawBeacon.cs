namespace Beacon.Web.Commands.Rendering;

/// <summary>Draws the Beacon as a small, unshaded yellow square at its tile centre. Needs an active camera.</summary>
public sealed class DrawBeacon(TileMap tileMap)
{
    private const int MarkerSize = 4;

    public void Execute()
    {
        var offset = (TileMap.TileSize - MarkerSize) / 2;
        Raylib.DrawRectangle(
            tileMap.BeaconTile.X * TileMap.TileSize + offset,
            tileMap.BeaconTile.Y * TileMap.TileSize + offset,
            MarkerSize,
            MarkerSize,
            Color.Yellow);
    }
}
