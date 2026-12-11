namespace Beacon.PixelSnap.Commands.Grid;

/// <summary>
/// Finds the art pixel grid: tries every size, and every offset per axis, and ranks sizes by the summed axis scores.
/// A given size or offset is used as is. Returns distinct sizes, best first.
/// </summary>
/// <remarks>
/// Sizes are searched coarsely (every 0.05 source pixels, offsets every 0.25), then the best is refined (sizes every
/// 0.01 within 0.05 of it, offsets every 0.05). Sizes and offsets are rounded to two decimals, so a generator's
/// exact 8 is reported as 8, not 7.9999.
/// </remarks>
public sealed class DetectPixelGrid(MeasureEdgeProfile measureEdgeProfile, ScoreGridAxis scoreGridAxis)
{
    public const double MinSize = 2;
    public const double MaxSize = 64;

    /// <summary>A size must fit this many times into the image's shorter side.</summary>
    public const int MinCells = 8;

    public const int RunnersUp = 4;

    private const double CoarseSizeStep = 0.05;
    private const double CoarseOffsetStep = 0.25;
    private const double FineSizeStep = 0.01;
    private const double FineOffsetStep = 0.05;
    private const double DistinctSizes = 0.25;

    public IReadOnlyList<GridCandidate> Execute(RgbaImage image, double? pixelSize, double? offsetX, double? offsetY)
    {
        var profileX = measureEdgeProfile.Execute(image, ProfileAxis.X);
        var profileY = measureEdgeProfile.Execute(image, ProfileAxis.Y);
        GridCandidate Fit(double size, double offsetStep) =>
            this.Fit(profileX, profileY, size, offsetX, offsetY, offsetStep);

        if (pixelSize is { } given)
        {
            return [Fit(size: given, FineOffsetStep)];
        }

        var largest = Math.Clamp(value: (double)Math.Min(image.Width, image.Height) / MinCells, MinSize, MaxSize);
        var coarse = Sizes(
            from: MinSize,
            to: largest,
            CoarseSizeStep
        ).Select(size => Fit(size, CoarseOffsetStep)).ToList();
        var roughBest = Best(coarse);

        var fineFrom = Math.Max(MinSize, roughBest.Grid.PixelSize - CoarseSizeStep);
        var fineTo = Math.Min(largest, roughBest.Grid.PixelSize + CoarseSizeStep);
        var best = Best(Sizes(fineFrom, fineTo, FineSizeStep).Select(size => Fit(size, FineOffsetStep)));

        var candidates = new List<GridCandidate> { best };
        foreach (var candidate in coarse.OrderByDescending(c => c.Score))
        {
            if (candidates.Count > RunnersUp)
            {
                break;
            }

            if (candidates.All(c => Math.Abs(c.Grid.PixelSize - candidate.Grid.PixelSize) > DistinctSizes))
            {
                candidates.Add(candidate);
            }
        }

        return candidates;
    }

    private GridCandidate Fit(
        EdgeProfile profileX, EdgeProfile profileY, double size, double? offsetX, double? offsetY, double offsetStep)
    {
        var (x, scoreX) = Place(profileX, size, given: offsetX, offsetStep);
        var (y, scoreY) = Place(profileY, size, given: offsetY, offsetStep);
        return new GridCandidate(new PixelGrid(PixelSize: size, OffsetX: x, OffsetY: y), Score: scoreX + scoreY);
    }

    /// <summary>The given offset (wrapped into the grid), or the best-scoring one; the earliest wins a tie.</summary>
    private (double Offset, double Score) Place(EdgeProfile profile, double size, double? given, double step)
    {
        if (given is { } offset)
        {
            var wrapped = offset - Math.Floor(offset / size) * size;
            return (wrapped, scoreGridAxis.Execute(profile, pixelSize: size, offset: wrapped));
        }

        var best = (Offset: 0.0, Score: double.NegativeInfinity);
        for (var k = 0; k * step < size; k++)
        {
            var candidate = Math.Round(value: k * step, digits: 2);
            var score = scoreGridAxis.Execute(profile, pixelSize: size, offset: candidate);
            if (score > best.Score)
            {
                best = (candidate, score);
            }
        }

        return best;
    }

    private static IEnumerable<double> Sizes(double from, double to, double step)
    {
        for (var k = 0; from + k * step <= to + 1e-9; k++)
        {
            yield return Math.Round(value: from + k * step, digits: 2);
        }
    }

    /// <summary>Highest score; the earliest (smallest size) wins a tie.</summary>
    private static GridCandidate Best(IEnumerable<GridCandidate> candidates) =>
        candidates.Aggregate((best, next) => next.Score > best.Score ? next : best);
}
