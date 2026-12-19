namespace Beacon.Core.Models.World;

/// <summary>
/// A Secondary Region read from its file: the region, the names of the tile sheets its tile slots pick (see
/// <see cref="TileId"/>), and its tiles over its full bounds, indexed <c>[x, y]</c> from the
/// bounds' top-left corner. <see cref="Mask"/>, if the region has one, is over the same bounds: true hides the tiles under
/// that world tile. Every tile outside the bounds is always masked, so it is never stored.
/// </summary>
public sealed record SecondaryRegionTiles(WorldRegion Region, IReadOnlyList<string> Sheets, int[,] Tiles, bool[,]? Mask = null);
