namespace Beacon.SpriteStabilizer.Commands.Rebuild;

/// <summary>
/// What to do with the pixels a part uncovers when it moves differently from the part it is attached to. Those between
/// the two keep the part's own edge, which joins them again; those on its far side are left empty, so that its end is not
/// drawn twice.
/// </summary>
public sealed class FindGapFill
{
    public GapFill Execute(RecipePart part, RecipePart neighbor, int frame)
    {
        if (part.Offsets[frame] is not { } moved || neighbor.Offsets[frame] is not { } stayed)
        {
            return new GapFill(Bridged: [], Emptied: []);
        }

        var (dx, dy) = (moved.X - stayed.X, moved.Y - stayed.Y);
        var uncovered = part.Mask
            .Where(point => !part.Mask.Contains(new PixelPoint(X: point.X - dx, Y: point.Y - dy)))
            .ToLookup(point =>
                FacesNeighbor(point, part, neighbor, stepX: -Math.Sign(dx), stepY: 0)
                || FacesNeighbor(point, part, neighbor, stepX: 0, stepY: -Math.Sign(dy)));
        return new GapFill(Bridged: [.. uncovered[true]], Emptied: [.. uncovered[false]]);
    }

    /// <summary>Whether going back against the move, the first pixel outside the part is the neighbor's.</summary>
    private static bool FacesNeighbor(PixelPoint point, RecipePart part, RecipePart neighbor, int stepX, int stepY)
    {
        if (stepX == 0 && stepY == 0)
        {
            return false;
        }

        while (part.Mask.Contains(point))
        {
            point = new PixelPoint(X: point.X + stepX, Y: point.Y + stepY);
        }

        return neighbor.Mask.Contains(point);
    }
}
