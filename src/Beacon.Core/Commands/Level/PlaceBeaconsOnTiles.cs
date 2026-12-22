namespace Beacon.Core.Commands.Level;

/// <summary>Gives every part of every Beacon its sprite sheets and stands the Beacon so that its crystal is at its tile.</summary>
public sealed class PlaceBeaconsOnTiles(TileMap tileMap, BeaconSheets beaconSheets)
{
    public void Execute()
    {
        foreach (var beacon in tileMap.Beacons)
        {
            foreach (var part in beacon.Parts)
            {
                part.Sprite.Sheets = beaconSheets.Sheets;
            }

            var foot = LevelBeacon.FootFromTileCentre;
            beacon.Position.X = beacon.Tile.X * TileMap.TileSize + TileMap.TileSize / 2 + foot.X;
            beacon.Position.Y = beacon.Tile.Y * TileMap.TileSize + TileMap.TileSize / 2 + foot.Y;
        }
    }
}
