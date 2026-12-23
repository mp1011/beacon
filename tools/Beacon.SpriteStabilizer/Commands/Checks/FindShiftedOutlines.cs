namespace Beacon.SpriteStabilizer.Commands.Checks;

/// <summary>
/// Finds pairs of frames with the same outline a pixel or two apart once both are placed by their origins, as the game
/// draws them. Such a sprite jumps in play though its art is right: an origin or region is off. Every pair is compared,
/// since an animation may start in another shape than the rest of it.
/// </summary>
public sealed class FindShiftedOutlines
{
    private const int MaxShift = 2;

    /// <summary>The share of the outline's pixels that may still differ when it matches.</summary>
    private const double Tolerance = 0.02;

    public IReadOnlyList<ShiftedOutline> Execute(IReadOnlyList<RgbaImage> images, IReadOnlyList<SpriteFrame> frames)
    {
        var outlines = images.Zip(frames).Select(pair => Outline(image: pair.First, pair.Second.Origin)).ToList();
        return (
            from frame in Enumerable.Range(start: 0, outlines.Count)
            from other in Enumerable.Range(start: frame + 1, count: outlines.Count - frame - 1)
            let match = FindBestMove(outlines, frame, other)
            where match.Shifted <= outlines[frame].Count * Tolerance && match.Shifted * 2 < match.InPlace
            select match).ToList();
    }

    private static ShiftedOutline FindBestMove(List<HashSet<PixelPoint>> outlines, int frame, int other)
    {
        var (target, outline) = (outlines[frame], outlines[other]);
        var moves = Enumerable.Range(start: -MaxShift, count: 2 * MaxShift + 1).ToList();
        var inPlace = CountDifferent(outline, target, dx: 0, dy: 0);
        return (
            from dy in moves
            from dx in moves
            let different = CountDifferent(outline, target, dx, dy)
            orderby different, Math.Abs(dx) + Math.Abs(dy)
            select new ShiftedOutline(
                frame,
                other,
                Shift: new PixelPoint(X: dx, Y: dy),
                inPlace,
                Shifted: different
            )).First();
    }

    /// <summary>The opaque pixels, relative to the origin.</summary>
    private static HashSet<PixelPoint> Outline(RgbaImage image, PixelPoint origin) => (
        from y in Enumerable.Range(start: 0, count: image.Height)
        from x in Enumerable.Range(start: 0, count: image.Width)
        where image[x, y].A != 0
        select new PixelPoint(X: x - origin.X, Y: y - origin.Y)).ToHashSet();

    private static int CountDifferent(HashSet<PixelPoint> outline, HashSet<PixelPoint> target, int dx, int dy)
    {
        var shared = outline.Count(point => target.Contains(new PixelPoint(X: point.X + dx, Y: point.Y + dy)));
        return outline.Count + target.Count - 2 * shared;
    }
}
