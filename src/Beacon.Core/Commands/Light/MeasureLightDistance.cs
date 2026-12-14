namespace Beacon.Core.Commands.Light;

/// <summary>
/// A Main Layer tile's distance from the nearest light, in tiles: its light value. An empty tile uses its traced light
/// path, so a tile no light reaches is +∞. A solid tile uses its straight-line distance from the nearest active Beacon
/// tile, centre to centre, even when it is hidden from the Beacon. With no active Beacon every tile is +∞.
/// </summary>
public sealed class MeasureLightDistance(TileMap tileMap, LightMap lightMap, FindTileType findTileType)
{
    public float Execute(TileCoordinate tile)
    {
        if (findTileType.Execute(tile) != TileType.Solid)
        {
            return lightMap.PathLengthAt(tile);
        }

        var nearest = float.PositiveInfinity;
        foreach (var beacon in tileMap.Beacons)
        {
            if (beacon.Active)
            {
                nearest = Math.Min(
                    val1: nearest,
                    val2: MathF.Sqrt(Square(tile.X - beacon.Tile.X) + Square(tile.Y - beacon.Tile.Y))
                );
            }
        }

        return nearest;
    }

    private static float Square(float value) => value * value;
}
