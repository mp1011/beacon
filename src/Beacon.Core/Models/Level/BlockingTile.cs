namespace Beacon.Core.Models.Level;

/// <summary>
/// A tile that stops a body, and the world pixels at which it does: <see cref="Top"/> for one coming down and
/// <see cref="Bottom"/> for one going up. On a slanted line these are the line's height at the body's origin.
/// </summary>
public readonly record struct BlockingTile(TileCoordinate Tile, int Top, int Bottom, bool IsPlatform = false);
