namespace Beacon.Core.Commands.World;

/// <summary>
/// Why the region at <c>index</c> (-1 for a new one) cannot take these bounds, or null if it can. Each side of a main
/// region is <see cref="TileRegion.MinSize"/> to <see cref="TileRegion.MaxSize"/> tiles and main regions never overlap.
/// Each side of a Secondary Region is 1 to <see cref="MaxSecondarySize"/> tiles, and it may overlap; only its painted
/// tiles are held to <see cref="TileRegion.MaxSize"/> (see <see cref="WriteSecondaryRegion"/>).
/// </summary>
public sealed class CheckWorldRegionPlacement
{
    /// <summary>The most a <c>.secondary</c> file can hold on a side.</summary>
    public const int MaxSecondarySize = ushort.MaxValue;

    public string? Execute(IReadOnlyList<WorldRegion> regions, Rectangle bounds, int index, bool secondary = false)
    {
        var min = secondary ? 1 : TileRegion.MinSize;
        var max = secondary ? MaxSecondarySize : TileRegion.MaxSize;
        if (bounds.Width < min || bounds.Width > max || bounds.Height < min || bounds.Height > max)
        {
            return $"A region is {min} to {max} tiles on each side, not {bounds.Width}x{bounds.Height}.";
        }

        if (secondary)
        {
            return null;
        }

        // Touching edges do not intersect.
        var other = regions.Where((region, at) => at != index && region.Bounds.IntersectsWith(bounds)).FirstOrDefault();
        return other is null ? null : $"It overlaps the region '{other.Name}'.";
    }
}
