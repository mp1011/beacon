namespace Beacon.PixelSnap.Commands.Palette;

/// <summary>
/// Reduces the opaque pixels to at most <c>colors</c> colors: median cut, refined by a few k-means passes.
/// Only RGB changes: alpha is kept, and fully transparent pixels are left alone. Deterministic: colors are
/// processed in a fixed order and ties go to the lowest index.
/// </summary>
public sealed class QuantizePalette
{
    public const int Refinements = 10;

    public QuantizedImage Execute(RgbaImage image, int colors)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(value: colors, other: 1);

        var weights = new SortedDictionary<int, int>();
        foreach (var p in image.Pixels.Where(p => p.A != 0))
        {
            var key = Pack(p);
            weights[key] = weights.GetValueOrDefault(key) + 1;
        }

        var distinct = weights.Keys.Select(Unpack).ToArray();
        var counts = weights.Values.ToArray();
        if (distinct.Length <= colors)
        {
            return new QuantizedImage(Image: Copy(image), PaletteSize: distinct.Length, Error: 0);
        }

        var centroids = MedianCut(colors: distinct, counts, boxCount: colors);
        for (var pass = 0; pass < Refinements; pass++)
        {
            centroids = Recenter(colors: distinct, counts, centroids);
        }

        var palette = centroids.Select(c => new[] { Math.Round(c[0]), Math.Round(c[1]), Math.Round(c[2]) }).ToArray();
        var mapping = new Dictionary<int, double[]>();
        double squaredError = 0;
        long opaque = 0;
        for (var i = 0; i < distinct.Length; i++)
        {
            var color = palette[Nearest(color: distinct[i], palette)];
            mapping[Pack(distinct[i])] = color;
            squaredError += Distance(a: distinct[i], b: color) * counts[i];
            opaque += counts[i];
        }

        var result = new RgbaImage(image.Width, image.Height);
        for (var i = 0; i < image.Pixels.Length; i++)
        {
            var p = image.Pixels[i];
            if (p.A == 0)
            {
                result.Pixels[i] = p;
                continue;
            }

            var c = mapping[Pack(p)];
            result.Pixels[i] = new Rgba(R: (byte)c[0], G: (byte)c[1], B: (byte)c[2], p.A);
        }

        var used = mapping.Values.Select(c => Pack(c)).Distinct().Count();
        return new QuantizedImage(Image: result, PaletteSize: used, Error: Math.Sqrt(squaredError / (3.0 * opaque)));
    }

    /// <summary>
    /// Variance-based median cut: splits the box whose channel varies most (by weighted squared deviation) along that
    /// channel, at the point that best separates the two halves (Otsu), until there are enough boxes. Splitting at
    /// the best separation rather than the median keeps a cluster of near-identical colors in one box.
    /// </summary>
    private static double[][] MedianCut(double[][] colors, int[] counts, int boxCount)
    {
        var boxes = new List<int[]> { Enumerable.Range(start: 0, count: colors.Length).ToArray() };
        while (boxes.Count < boxCount)
        {
            var (boxIndex, channel, largest) = (-1, 0, 0.0);
            for (var b = 0; b < boxes.Count; b++)
            {
                var mean = Mean(colors, counts, indexes: boxes[b]);
                for (var ch = 0; ch < 3; ch++)
                {
                    var spread = boxes[b].Sum(i => counts[i] * (colors[i][ch] - mean[ch]) * (colors[i][ch] - mean[ch]));
                    if (spread > largest)
                    {
                        (boxIndex, channel, largest) = (b, ch, spread);
                    }
                }
            }

            if (boxIndex < 0)
            {
                break;
            }

            var sorted = boxes[boxIndex].OrderBy(i => colors[i][channel]).ThenBy(i => i).ToArray();
            var split = BestSplit(
                values: sorted.Select(i => colors[i][channel]).ToArray(),
                weights: sorted.Select(i => counts[i]).ToArray()
            );
            boxes[boxIndex] = sorted[..split];
            boxes.Insert(index: boxIndex + 1, item: sorted[split..]);
        }

        return boxes.Select(box => Mean(colors, counts, indexes: box)).ToArray();
    }

    /// <summary>
    /// Where to cut sorted, weighted values in two (the first index of the upper half) so the halves' means are
    /// furthest apart, weighted by their sizes (Otsu's between-class variance). Never cuts between equal values.
    /// </summary>
    private static int BestSplit(double[] values, int[] weights)
    {
        double total = weights.Sum(w => (double)w), totalSum = values.Select((v, i) => v * weights[i]).Sum();
        double lowWeight = 0, lowSum = 0, bestScore = -1;
        var best = 1;
        for (var split = 1; split < values.Length; split++)
        {
            lowWeight += weights[split - 1];
            lowSum += values[split - 1] * weights[split - 1];
            if (values[split] == values[split - 1])
            {
                continue;
            }

            var highWeight = total - lowWeight;
            var difference = lowSum / lowWeight - (totalSum - lowSum) / highWeight;
            var score = lowWeight * highWeight * difference * difference;
            if (score > bestScore)
            {
                (best, bestScore) = (split, score);
            }
        }

        return best;
    }

    /// <summary>One k-means pass: each color joins its nearest centroid, which moves to its members' mean.</summary>
    private static double[][] Recenter(double[][] colors, int[] counts, double[][] centroids)
    {
        var members = centroids.Select(_ => new List<int>()).ToArray();
        for (var i = 0; i < colors.Length; i++)
        {
            members[Nearest(colors[i], palette: centroids)].Add(i);
        }

        return centroids.Select((c, k) => members[k].Count == 0 ? c : Mean(
            colors,
            counts,
            indexes: members[k]
        )).ToArray();
    }

    private static double[] Mean(double[][] colors, int[] counts, IEnumerable<int> indexes)
    {
        var sum = new double[3];
        long weight = 0;
        foreach (var i in indexes)
        {
            for (var ch = 0; ch < 3; ch++)
            {
                sum[ch] += colors[i][ch] * counts[i];
            }

            weight += counts[i];
        }

        return [sum[0] / weight, sum[1] / weight, sum[2] / weight];
    }

    private static int Nearest(double[] color, double[][] palette)
    {
        var (best, bestDistance) = (0, double.PositiveInfinity);
        for (var k = 0; k < palette.Length; k++)
        {
            var distance = Distance(a: color, b: palette[k]);
            if (distance < bestDistance)
            {
                (best, bestDistance) = (k, distance);
            }
        }

        return best;
    }

    private static double Distance(double[] a, double[] b) =>
        (a[0] - b[0]) * (a[0] - b[0]) + (a[1] - b[1]) * (a[1] - b[1]) + (a[2] - b[2]) * (a[2] - b[2]);

    private static int Pack(Rgba p) => p.R << 16 | p.G << 8 | p.B;

    private static int Pack(double[] c) => (int)c[0] << 16 | (int)c[1] << 8 | (int)c[2];

    private static double[] Unpack(int key) => [key >> 16 & 0xFF, key >> 8 & 0xFF, key & 0xFF];

    private static RgbaImage Copy(RgbaImage image)
    {
        var copy = new RgbaImage(image.Width, image.Height);
        image.Pixels.CopyTo(array: copy.Pixels, index: 0);
        return copy;
    }
}
