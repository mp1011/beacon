namespace Beacon.PixelSnap.Commands.Sampling;

/// <summary>
/// One output pixel per grid cell whose center lies in the source. Only the middle of each cell is sampled, away
/// from blurred edges: the cell is opaque when most samples reach the alpha threshold, and then takes the per-channel
/// median of its opaque samples at full alpha; otherwise it is transparent.
/// </summary>
public sealed class SampleArtPixels
{
    /// <summary>The share of the cell skipped on each side.</summary>
    public const double Margin = 0.25;

    public RgbaImage Execute(RgbaImage source, PixelGrid grid, byte alphaThreshold)
    {
        var (firstColumn, columns) = Cells(length: source.Width, grid.PixelSize, grid.OffsetX);
        var (firstRow, rows) = Cells(length: source.Height, grid.PixelSize, grid.OffsetY);
        var art = new RgbaImage(width: columns, height: rows);
        var (reds, greens, blues) = (new List<byte>(), new List<byte>(), new List<byte>());

        for (var row = 0; row < rows; row++)
        {
            var (top, bottom) = Span(
                start: grid.OffsetY + (firstRow + row) * grid.PixelSize,
                grid.PixelSize,
                length: source.Height
            );
            for (var column = 0; column < columns; column++)
            {
                var (left, right) = Span(
                    start: grid.OffsetX + (firstColumn + column) * grid.PixelSize,
                    grid.PixelSize,
                    length: source.Width
                );
                reds.Clear();
                greens.Clear();
                blues.Clear();
                var samples = 0;
                for (var y = top; y <= bottom; y++)
                {
                    for (var x = left; x <= right; x++)
                    {
                        samples++;
                        var p = source[x, y];
                        if (p.A >= alphaThreshold)
                        {
                            reds.Add(p.R);
                            greens.Add(p.G);
                            blues.Add(p.B);
                        }
                    }
                }

                art[column, row] = reds.Count * 2 > samples
                    ? new Rgba(R: Median(reds), G: Median(greens), B: Median(blues), A: 255)
                    : Rgba.Transparent;
            }
        }

        return art;
    }

    /// <summary>The first cell index whose center is at or after 0, and how many centers fall before the length.</summary>
    private static (int First, int Count) Cells(int length, double size, double offset)
    {
        var first = (int)Math.Ceiling(-offset / size - 0.5);
        var last = (int)Math.Ceiling((length - offset) / size - 0.5) - 1;
        return (first, last - first + 1);
    }

    /// <summary>
    /// The source pixels, inclusive, whose centers lie in the middle of the cell starting at <paramref name="start"/>;
    /// at least the pixel under the cell's center.
    /// </summary>
    private static (int From, int To) Span(double start, double size, int length)
    {
        var from = (int)Math.Ceiling(start + size * Margin - 0.5);
        var to = (int)Math.Floor(start + size * (1 - Margin) - 0.5);
        if (from > to)
        {
            from = to = (int)Math.Floor(start + size / 2);
        }

        return (Math.Clamp(value: from, min: 0, max: length - 1), Math.Clamp(value: to, min: 0, max: length - 1));
    }

    private static byte Median(List<byte> values)
    {
        values.Sort();
        return values[values.Count / 2];
    }
}
