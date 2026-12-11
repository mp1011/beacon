namespace Beacon.PixelSnap.Commands.Tiles;

/// <summary>
/// Finds the columns (X) or rows (Y) that look like a separator line: mostly one dark color along their whole length.
/// Returns runs of adjacent ones, in order.
/// </summary>
public sealed class MeasureSeparatorLines
{
    /// <summary>A line's median color must be darker than this (luma, 0..255).</summary>
    public const double MaxLuma = 64;

    /// <summary>The share of a line's pixels that must be near its median color.</summary>
    public const double MinShare = 0.75;

    /// <summary>Largest per-channel difference from the median that still counts as that color.</summary>
    public const int ColorSpread = 24;

    public IReadOnlyList<SeparatorRun> Execute(RgbaImage image, ProfileAxis axis)
    {
        var (lines, length) = axis == ProfileAxis.X ? (image.Width, image.Height) : (image.Height, image.Width);
        var runs = new List<SeparatorRun>();
        var line = new Rgba[length];
        int? start = null;
        for (var i = 0; i <= lines; i++)
        {
            var separates = false;
            if (i < lines)
            {
                for (var j = 0; j < length; j++)
                {
                    line[j] = axis == ProfileAxis.X ? image[i, j] : image[j, i];
                }

                separates = IsSeparator(line);
            }

            if (separates)
            {
                start ??= i;
            }
            else if (start is { } first)
            {
                runs.Add(new SeparatorRun(Start: first, End: i));
                start = null;
            }
        }

        return runs;
    }

    private static bool IsSeparator(Rgba[] line)
    {
        var opaque = line.Where(p => p.A >= PixelSnapOptions.DefaultAlphaThreshold).ToList();
        if (opaque.Count < line.Length * MinShare)
        {
            return false;
        }

        var r = Median(opaque.Select(p => p.R));
        var g = Median(opaque.Select(p => p.G));
        var b = Median(opaque.Select(p => p.B));
        if (0.299 * r + 0.587 * g + 0.114 * b >= MaxLuma)
        {
            return false;
        }

        var near = opaque.Count(p =>
            Math.Abs(p.R - r) <= ColorSpread && Math.Abs(p.G - g) <= ColorSpread && Math.Abs(p.B - b) <= ColorSpread);
        return near >= line.Length * MinShare;
    }

    private static int Median(IEnumerable<byte> values)
    {
        var sorted = values.Order().ToArray();
        return sorted[sorted.Length / 2];
    }
}
