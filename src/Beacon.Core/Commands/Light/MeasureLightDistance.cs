namespace Beacon.Core.Commands.Light;

/// <summary>
/// A Main Layer tile's distance from the nearest light, in tiles: its light value, read from the light map for every
/// tile. A solid tile already holds the value of its nearest lit empty neighbour (see <see cref="SpreadLightWindow"/>).
/// A tile no light reaches, and every tile with no active Beacon, is +∞.
/// </summary>
public sealed class MeasureLightDistance(TileMap tileMap, LightMap lightMap, FindTileType findTileType)
{
    public float Execute(TileCoordinate tile) => lightMap.PathLengthAt(tile);
}
