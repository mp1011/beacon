namespace Beacon.Core.Commands.Level;

/// <summary>Gives every Beacon its sprite sheets and puts its origin (the centre of its crystal) on the centre of its tile.</summary>
public sealed class PlaceBeaconsOnTiles(TileMap tileMap, BeaconSheets beaconSheets)
{
    public void Execute()
    {
        foreach (var beacon in tileMap.Beacons)
        {
            beacon.Sprite.Sheets = beaconSheets.Sheets;
            beacon.Position.X = beacon.Tile.X * TileMap.TileSize + TileMap.TileSize / 2;
            beacon.Position.Y = beacon.Tile.Y * TileMap.TileSize + TileMap.TileSize / 2;
        }
    }
}
