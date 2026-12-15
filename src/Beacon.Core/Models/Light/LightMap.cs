namespace Beacon.Core.Models.Light;

/// <summary>
/// The light of the level's active Beacons, traced when a level starts and again whenever a Beacon lights. Each Beacon
/// has a <see cref="LightWindow"/>: a square window of the Main Layer holding, for every tile, the length in tiles of
/// the shortest light path from that Beacon's tile centre to the tile's centre. A tile's path length is the shortest of
/// its windows'. Unreached tiles, tiles outside every window, and every tile of a level with no active Beacon are
/// positive infinity.
/// </summary>
public sealed class LightMap
{
    /// <summary>Path length, in tiles, at which light fades to pure darkness: twelve 320 px screen widths.</summary>
    public const int FalloffRadius = 12 * Camera.ViewWidth / TileMap.TileSize;

    /// <summary>One window per active Beacon.</summary>
    public IReadOnlyList<LightWindow> Windows { get; set; } = [];

    /// <summary>The shortest path length at a tile over every window, or positive infinity outside them all.</summary>
    public float PathLengthAt(TileCoordinate tile)
    {
        var shortest = float.PositiveInfinity;
        foreach (var window in Windows)
        {
            shortest = Math.Min(val1: shortest, val2: window.PathLengthAt(tile));
        }

        return shortest;
    }
}
