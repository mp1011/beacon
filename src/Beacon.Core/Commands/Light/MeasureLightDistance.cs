namespace Beacon.Core.Commands.Light;

/// <summary>
/// A Main Layer tile's distance from the Beacon, in tiles: its light value. An empty tile uses its traced light path,
/// so a tile no light reaches is +∞. A solid tile uses its straight-line distance from the Beacon tile, centre to
/// centre, even when it is hidden from the Beacon.
/// </summary>
public sealed class MeasureLightDistance(TileMap tileMap, LightMap lightMap, FindTileType findTileType)
{
    public float Execute(TileCoordinate tile) => findTileType.Execute(tile) == TileType.Solid
        ? MathF.Sqrt(Square(tile.X - tileMap.BeaconTile.X) + Square(tile.Y - tileMap.BeaconTile.Y))
        : lightMap.PathLengthAt(tile);

    private static float Square(float value) => value * value;
}
