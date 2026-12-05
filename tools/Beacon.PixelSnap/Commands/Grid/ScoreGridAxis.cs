namespace Beacon.PixelSnap.Commands.Grid;

/// <summary>
/// How well grid lines every <c>pixelSize</c> from <c>offset</c> fall on edges: the share of the profile's edge
/// strength caught near the lines, minus the share of boundaries "near the lines" covers (what any grid catches by
/// chance). "Near" is a triangular window, so a blurred edge still counts and the score peaks on its center.
/// A grid denser than the truth covers nearly everything and nets about 0; a multiple of the true size misses the
/// edges between its lines. Ranges -1..1; a flat profile scores 0.
/// </summary>
public sealed class ScoreGridAxis
{
    /// <summary>Half-width of a line's window in source pixels, capped at half the size so windows never overlap.</summary>
    public const double LineReach = 2;

    public double Execute(EdgeProfile profile, double pixelSize, double offset)
    {
        var values = profile.Values;
        var last = values.Length - 1;
        if (profile.Mean <= 0 || last < 1)
        {
            return 0;
        }

        var reach = Math.Min(LineReach, pixelSize / 2);
        var first = offset - Math.Ceiling((offset - 1 + reach) / pixelSize) * pixelSize; // first line reaching boundary 1
        double caught = 0, covered = 0;
        for (var k = 0; ; k++)
        {
            var line = first + k * pixelSize;
            if (line - reach > last)
            {
                break;
            }

            for (var i = Math.Max(1, (int)Math.Ceiling(line - reach)); i <= last && i < line + reach; i++)
            {
                var weight = 1 - Math.Abs(i - line) / reach;
                if (weight > 0)
                {
                    caught += values[i] * weight;
                    covered += weight;
                }
            }
        }

        return (caught / profile.Mean - covered) / last;
    }
}
