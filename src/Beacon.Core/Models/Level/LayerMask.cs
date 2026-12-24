namespace Beacon.Core.Models.Level;

/// <summary>
/// The Main Layer tiles on which a <see cref="TileLayer"/> is hidden: every tile outside <see cref="Extent"/>, and those
/// of <see cref="Hidden"/> (world tiles).
/// </summary>
public sealed record LayerMask(Rectangle Extent, IReadOnlySet<TileCoordinate> Hidden)
{
    public bool Hides(int x, int y) => !Extent.Contains(x: x, y: y) || Hidden.Contains(new TileCoordinate(X: x, Y: y));
}
