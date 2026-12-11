namespace Beacon.Core.Commands.Light;

/// <summary>
/// How brightly a Main Layer tile is lit, from 0 (pure darkness) to 1 (its original colour), fading linearly to 0 at
/// <see cref="LightMap.FalloffRadius"/>. A solid tile is lit by its straight-line distance from the Beacon, centre to
/// centre; an empty tile by its traced light path, so a tile no light reaches is dark.
/// </summary>
public sealed class MeasureTileBrightness(TileMap tileMap, LightMap lightMap, FindTileType findTileType)
{
    public float Execute(TileCoordinate tile)
    {
        var distance = findTileType.Execute(tile) == TileType.Solid
            ? MathF.Sqrt(Square(tile.X - tileMap.BeaconTile.X) + Square(tile.Y - tileMap.BeaconTile.Y))
            : lightMap.PathLengthAt(tile);

        return Math.Clamp(value: 1 - distance / LightMap.FalloffRadius, min: 0f, max: 1f);
    }

    private static float Square(float value) => value * value;
}
