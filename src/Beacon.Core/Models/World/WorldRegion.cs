namespace Beacon.Core.Models.World;

/// <summary>
/// A named rectangle of the world, in tiles. A region of the Main Layer has no <see cref="Layer"/>; a Secondary Region
/// does. <see cref="TileSets"/> names the tile sets the region lists, in slot order (see <see cref="TileId"/>); null means
/// the one default set, <see cref="TileSheet.DefaultName"/>. A region file, not <c>regions.json</c>, holds the list.
/// </summary>
public sealed record WorldRegion(
    string Name,
    Rectangle Bounds,
    SecondaryLayer? Layer = null,
    IReadOnlyList<string>? TileSets = null)
{
    private static readonly string[] DefaultTileSets = [TileSheet.DefaultName];

    /// <summary>The listed tile sets, never empty.</summary>
    public IReadOnlyList<string> Sets => TileSets ?? DefaultTileSets;

    /// <summary>
    /// Compares the listed sets by name and order, so the one default set equals an explicit list of it.
    /// </summary>
    public bool Equals(WorldRegion? other) =>
        other is not null && Name == other.Name && Bounds.Equals(other.Bounds) && Equals(objA: Layer, objB: other.Layer)
        && Sets.SequenceEqual(other.Sets);

    public override int GetHashCode() => HashCode.Combine(Name, Bounds, Layer);
}
