namespace Beacon.WorldMapEditor.Commands.Generation;

/// <summary>
/// Draws mountains end to end until they cover the width, the first starting at or left of column 0. Peaks come from the
/// top of the mountain range and valleys from the bottom, so every mountain has slopes. A mountain too steep for the
/// step limit is widened, as far as the widest allowed.
/// </summary>
public sealed class DrawMountains
{
    /// <summary>The part of the range peaks are drawn from, and again the part valleys are drawn from.</summary>
    private const double Band = 0.4;

    /// <summary>
    /// A slope averaging half the step limit leaves room for the curve and the roughness. Such a slope is this many
    /// widths per tile of relief, over the step limit.
    /// </summary>
    private const double WidthPerRelief = 4;

    public IReadOnlyList<Mountain> Execute(WorldGenerationSettings settings, Random random)
    {
        var band = ((double)settings.LowestY - settings.HighestY) * Band;
        var lead = random.NextDouble();
        var valley = settings.LowestY - random.NextDouble() * band;
        var start = 0.0;
        var mountains = new List<Mountain>();
        while (start < settings.Width)
        {
            var peak = settings.HighestY + random.NextDouble() * band;
            var next = settings.LowestY - random.NextDouble() * band;
            var width = Width(settings, random, relief: Math.Max(valley, val2: next) - peak);
            if (mountains.Count == 0)
            {
                start = -lead * width;
            }

            mountains.Add(new Mountain(start, width, StartY: valley, PeakY: peak, EndY: next));
            start += width;
            valley = next;
        }

        return mountains;
    }

    private static double Width(WorldGenerationSettings settings, Random random, double relief)
    {
        var width = settings.MountainWidthMin
            + random.NextDouble() * (settings.MountainWidthMax - settings.MountainWidthMin);
        return settings.MaxStep == 0
            ? width
            : Math.Max(width, val2: Math.Min(WidthPerRelief * relief / settings.MaxStep, settings.MountainWidthMax));
    }
}
