namespace Beacon.SpriteStabilizer.Commands.Offsets;

/// <summary>
/// Tries every whole-pixel move of an area from the keyframe to another frame, best first; a tie goes to the smaller move.
/// A pixel costs 0 when it is the same and 1 when it is opaque on one side only or in a clearly different color, and
/// between those for a near color, since a generator redraws a part in slightly other shades.
/// </summary>
public sealed class ScoreOffsets
{
    /// <summary>The RGB distance from which two colors count as unrelated.</summary>
    private const double UnrelatedDistance = 128;

    public IReadOnlyList<OffsetScore> Execute(
        RgbaImage keyframe,
        RgbaImage frame,
        IReadOnlySet<PixelPoint> area,
        int range)
    {
        if (!area.Any(point => At(image: keyframe, point.X, point.Y).A != 0))
        {
            throw new FormatException("There is nothing in that area of the keyframe.");
        }

        var moves = Enumerable.Range(start: -range, count: 2 * range + 1).ToList();
        return (
            from dy in moves
            from dx in moves
            let score = Score(keyframe, frame, area, dx, dy)
            orderby score.Score descending, Math.Abs(dx) + Math.Abs(dy)
            select score).ToList();
    }

    private static OffsetScore Score(RgbaImage keyframe, RgbaImage frame, IReadOnlySet<PixelPoint> area, int dx, int dy)
    {
        var (count, identical, cost) = (0, 0, 0.0);
        foreach (var point in area)
        {
            var from = At(image: keyframe, point.X, point.Y);
            var to = At(image: frame, x: point.X + dx, y: point.Y + dy);
            if (from.A == 0 && to.A == 0)
            {
                continue;
            }

            count++;
            identical += from == to ? 1 : 0;
            cost += Cost(from, to);
        }

        return new OffsetScore(
            Offset: new PixelPoint(X: dx, Y: dy),
            Score: 1 - cost / count,
            Identical: (double)identical / count
        );
    }

    private static double Cost(Rgba from, Rgba to)
    {
        if (from.A == 0 || to.A == 0)
        {
            return 1;
        }

        var (red, green, blue) = (from.R - to.R, from.G - to.G, from.B - to.B);
        return Math.Min(1, Math.Sqrt(red * red + green * green + blue * blue) / UnrelatedDistance);
    }

    private static Rgba At(RgbaImage image, int x, int y) =>
        x >= 0 && y >= 0 && x < image.Width && y < image.Height ? image[x, y] : Rgba.Transparent;
}
