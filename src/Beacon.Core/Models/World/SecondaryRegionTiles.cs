namespace Beacon.Core.Models.World;

/// <summary>
/// A Secondary Region read from its file: the region, the names of the tile sheets its tile slots pick (see
/// <see cref="TileId"/>), and the rectangle of tiles the file stores, indexed <c>[x, y]</c> from the world tile
/// <see cref="TileOrigin"/> and empty elsewhere. <see cref="Mask"/>, if the region has one, holds the world tiles under
/// which the region's tiles are hidden. Every tile outside the bounds is always masked, so it is never stored.
/// </summary>
[ExceedsDependencyLimit("Plain data read from a .secondary file, not dependencies.")]
public sealed record SecondaryRegionTiles(
    WorldRegion Region,
    IReadOnlyList<string> Sheets,
    TileCoordinate TileOrigin,
    int[,] Tiles,
    IReadOnlySet<TileCoordinate>? Mask = null);
