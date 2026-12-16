namespace Beacon.WorldMapEditor.Commands.Generation;

/// <summary>
/// The y of the topmost ground tile of every column: the mountains, broken up by midpoint displacement, then a limit on
/// the step between neighbours. Everything random comes from one source seeded with the seed, drawn in a fixed order
/// (mountains, then each mountain's displacement from left to right).
/// </summary>
public sealed class GenerateWorldSurface(DrawMountains drawMountains)
{
    /// <summary>
    /// How a bump's height grows with its length. Below 1, short bumps are steeper than long ones, which looks rocky.
    /// </summary>
    private const double Ruggedness = 0.75;

    public int[] Execute(WorldGenerationSettings settings)
    {
        var random = new Random(settings.Seed);
        var mountains = drawMountains.Execute(settings, random);
        var heights = new double[settings.Width];
        Shape(heights, mountains, settings.PeakSharpness);
        Roughen(heights, mountains, settings.Roughness, random);

        var surface = heights
            .Select(y => (int)Math.Round(Reflect(y, highest: settings.HighestY, lowest: settings.LowestY)))
            .ToArray();
        LimitSteps(surface, settings.MaxStep);
        return surface;
    }

    private static void Shape(double[] heights, IReadOnlyList<Mountain> mountains, double sharpness)
    {
        var i = 0;
        for (var x = 0; x < heights.Length; x++)
        {
            while (i < mountains.Count - 1 && x >= mountains[i].Start + mountains[i].Width)
            {
                i++;
            }

            heights[x] = Height(mountains[i], x, sharpness);
        }
    }

    /// <summary>
    /// A raised cosine from the nearer valley to the peak. A sharpness above 1 pulls the slopes in under the peak,
    /// without flattening the valley.
    /// </summary>
    private static double Height(Mountain mountain, int x, double sharpness)
    {
        var along = (x - mountain.Start) / (mountain.Width / 2);
        var (valley, up) = along < 1 ? (mountain.StartY, along) : (mountain.EndY, 2 - along);
        var round = (1 - Math.Cos(up * Math.PI)) / 2;
        var rise = 1 - Math.Pow(x: 1 - round, y: 1 / sharpness);
        return valley + (mountain.PeakY - valley) * rise;
    }

    private static void Roughen(double[] heights, IReadOnlyList<Mountain> mountains, double roughness, Random random)
    {
        foreach (var mountain in mountains)
        {
            Displace(
                heights,
                left: ((int)Math.Round(mountain.Start), 0),
                right: ((int)Math.Round(mountain.Start + mountain.Width), 0),
                roughness,
                random
            );
        }
    }

    /// <summary>
    /// Midpoint displacement: the column half way between two is moved off the line joining their offsets, by up to an
    /// amount that grows with the distance between them and the roughness, and each half is then treated the same way. So
    /// bumps come at every size. The ends of a mountain stay put, so neighbours still meet.
    /// </summary>
    private static void Displace(
        double[] heights,
        (int X, double Offset) left,
        (int X, double Offset) right,
        double roughness,
        Random random
    )
    {
        var length = right.X - left.X;
        if (length < 2 || right.X <= 0 || left.X >= heights.Length)
        {
            return;
        }

        var x = left.X + length / 2;
        var along = (double)(x - left.X) / length;
        var offset = left.Offset + (right.Offset - left.Offset) * along
            + (random.NextDouble() * 2 - 1) * roughness * 2 * Math.Pow(x: length, y: Ruggedness);
        if (x >= 0 && x < heights.Length)
        {
            heights[x] += offset;
        }

        Displace(heights, left, right: (x, offset), roughness, random);
        Displace(heights, left: (x, offset), right, roughness, random);
    }

    /// <summary>
    /// Folds ground that left the mountain range back into it. Holding it at the edge would cut a plateau.
    /// </summary>
    private static double Reflect(double y, double highest, double lowest)
    {
        var folded = y < highest ? 2 * highest - y : y > lowest ? 2 * lowest - y : y;
        return Math.Clamp(value: folded, min: highest, max: lowest);
    }

    /// <summary>A forward then a backward pass; after both, no two neighbours differ by more than the step.</summary>
    private static void LimitSteps(int[] surface, int maxStep)
    {
        if (maxStep == 0)
        {
            return;
        }

        for (var x = 1; x < surface.Length; x++)
        {
            surface[x] = Math.Clamp(value: surface[x], min: surface[x - 1] - maxStep, max: surface[x - 1] + maxStep);
        }

        for (var x = surface.Length - 2; x >= 0; x--)
        {
            surface[x] = Math.Clamp(value: surface[x], min: surface[x + 1] - maxStep, max: surface[x + 1] + maxStep);
        }
    }
}
