namespace Beacon.Core.Models.World;

/// <summary>
/// A Secondary Region read from its file: the region, and its tiles over its full bounds, indexed <c>[x, y]</c> from the
/// bounds' top-left corner.
/// </summary>
public sealed record SecondaryRegionTiles(WorldRegion Region, string Sheet, int[,] Tiles);
