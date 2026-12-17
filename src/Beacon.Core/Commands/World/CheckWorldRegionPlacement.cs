namespace Beacon.Core.Commands.World;

/// <summary>
/// Why the region at <c>index</c> (-1 for a new one) cannot take these bounds, or null if it can: each side is
/// <see cref="TileRegion.MinSize"/> to <see cref="TileRegion.MaxSize"/> tiles and regions never overlap, unless
/// <c>allowOverlap</c> is set, as for Secondary Regions.
/// </summary>
public sealed class CheckWorldRegionPlacement
{
    public string? Execute(IReadOnlyList<WorldRegion> regions, Rectangle bounds, int index, bool allowOverlap = false)
    {
        if (!Allowed(bounds.Width) || !Allowed(bounds.Height))
        {
            return $"A region is {TileRegion.MinSize} to {TileRegion.MaxSize} tiles on each side, "
                + $"not {bounds.Width}x{bounds.Height}.";
        }

        if (allowOverlap)
        {
            return null;
        }

        // Touching edges do not intersect.
        var other = regions.Where((region, at) => at != index && region.Bounds.IntersectsWith(bounds)).FirstOrDefault();
        return other is null ? null : $"It overlaps the region '{other.Name}'.";
    }

    private static bool Allowed(int size) => size is >= TileRegion.MinSize and <= TileRegion.MaxSize;
}
