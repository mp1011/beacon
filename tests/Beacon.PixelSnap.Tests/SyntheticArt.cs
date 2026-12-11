namespace Beacon.PixelSnap.Tests;

/// <summary>
/// Builds test images: small pixel art, and that art upscaled the way an image generator draws it (a fractional
/// pixel size, an offset, softened edges and noise). Seeded, so every run builds the same images.
/// </summary>
public static class SyntheticArt
{
    public static readonly Rgba[] Palette =
    [
        new(R: 20, G: 110, B: 120, A: 255),
        new(R: 200, G: 50, B: 40, A: 255),
        new(R: 240, G: 230, B: 200, A: 255),
        new(R: 110, G: 70, B: 40, A: 255),
        new(R: 30, G: 30, B: 40, A: 255),
    ];

    /// <summary>Art whose pixels are random palette colors, with a transparent border one pixel wide.</summary>
    public static RgbaImage Art(int width, int height, int seed = 1)
    {
        var random = new Random(seed);
        var art = new RgbaImage(width, height);
        for (var y = 0; y < height; y++)
        {
            for (var x = 0; x < width; x++)
            {
                var border = x == 0 || y == 0 || x == width - 1 || y == height - 1;
                art[x, y] = border ? Rgba.Transparent : Palette[random.Next(Palette.Length)];
            }
        }

        return art;
    }

    /// <summary>
    /// Draws art at <paramref name="pixelSize"/> source pixels per art pixel, art pixel (0, 0) starting at
    /// (<paramref name="offsetX"/>, <paramref name="offsetY"/>); source pixels before the offset repeat the first art
    /// pixel. Then blurs with a 3x3 box (when <paramref name="soften"/>) and adds +-noise per channel.
    /// </summary>
    public static RgbaImage Upscale(
        RgbaImage art,
        double pixelSize,
        double offsetX = 0,
        double offsetY = 0,
        bool soften = true,
        int noise = 6,
        int seed = 7)
    {
        var width = (int)Math.Ceiling(art.Width * pixelSize + offsetX);
        var height = (int)Math.Ceiling(art.Height * pixelSize + offsetY);
        var sharp = new RgbaImage(width, height);
        for (var y = 0; y < height; y++)
        {
            var artY = Math.Clamp(value: (int)Math.Floor((y + 0.5 - offsetY) / pixelSize), min: 0, max: art.Height - 1);
            for (var x = 0; x < width; x++)
            {
                var artX = Math.Clamp(
                    value: (int)Math.Floor((x + 0.5 - offsetX) / pixelSize),
                    min: 0,
                    max: art.Width - 1
                );
                sharp[x, y] = art[artX, artY];
            }
        }

        return Degrade(sharp, soften, noise, seed);
    }

    public static readonly Rgba Separator = new(R: 8, G: 8, B: 8, A: 255);

    /// <summary>An opaque square tile of random palette colors.</summary>
    public static RgbaImage Tile(int size, int seed)
    {
        var random = new Random(seed);
        var tile = new RgbaImage(width: size, height: size);
        for (var i = 0; i < tile.Pixels.Length; i++)
        {
            tile.Pixels[i] = Palette[random.Next(Palette.Length)];
        }

        return tile;
    }

    /// <summary>
    /// Draws tiles (row by row, <paramref name="widths"/>.Length per row) as a generator would: each stretched to its
    /// column's width and row's height, framed by separator lines <paramref name="separator"/> pixels wide (0 for
    /// none), then softened and noised like <see cref="Upscale"/>.
    /// </summary>
    public static RgbaImage Sheet(
        IReadOnlyList<RgbaImage> tiles,
        double[] widths,
        double[] heights,
        int separator = 4,
        bool soften = true,
        int noise = 6,
        int seed = 7)
    {
        var width = (int)Math.Round(widths.Sum() + separator * (widths.Length + 1));
        var height = (int)Math.Round(heights.Sum() + separator * (heights.Length + 1));
        var sharp = new RgbaImage(width, height);
        Array.Fill(array: sharp.Pixels, value: Separator);

        var top = (double)separator;
        for (var row = 0; row < heights.Length; row++)
        {
            var left = (double)separator;
            for (var column = 0; column < widths.Length; column++)
            {
                var tile = tiles[row * widths.Length + column];
                for (var y = (int)Math.Round(top); y < (int)Math.Round(top + heights[row]); y++)
                {
                    var artY = Math.Clamp(
                        value: (int)Math.Floor((y + 0.5 - top) / heights[row] * tile.Height),
                        min: 0,
                        max: tile.Height - 1
                    );
                    for (var x = (int)Math.Round(left); x < (int)Math.Round(left + widths[column]); x++)
                    {
                        var artX = Math.Clamp(
                            value: (int)Math.Floor((x + 0.5 - left) / widths[column] * tile.Width),
                            min: 0,
                            max: tile.Width - 1
                        );
                        sharp[x, y] = tile[artX, artY];
                    }
                }

                left += widths[column] + separator;
            }

            top += heights[row] + separator;
        }

        return Degrade(sharp, soften, noise, seed);
    }

    private static RgbaImage Degrade(RgbaImage sharp, bool soften, int noise, int seed)
    {
        var (width, height) = (sharp.Width, sharp.Height);
        var soft = soften ? Blur(sharp) : sharp;
        var random = new Random(seed);
        var noisy = new RgbaImage(width, height);
        for (var i = 0; i < soft.Pixels.Length; i++)
        {
            var p = soft.Pixels[i];
            byte Jitter(byte value) => (byte)Math.Clamp(
                value: value + random.Next(minValue: -noise, maxValue: noise + 1),
                min: 0,
                max: 255
            );
            noisy.Pixels[i] = p.A == 0 ? new Rgba(
                R: 0,
                G: 0,
                B: 0,
                A: (byte)random.Next(minValue: 0, maxValue: 2)
            ) : new Rgba(
                R: Jitter(p.R),
                G: Jitter(p.G),
                B: Jitter(p.B),
                p.A
            );
        }

        return noisy;
    }

    private static RgbaImage Blur(RgbaImage image)
    {
        var blurred = new RgbaImage(image.Width, image.Height);
        for (var y = 0; y < image.Height; y++)
        {
            for (var x = 0; x < image.Width; x++)
            {
                int r = 0, g = 0, b = 0, a = 0, n = 0;
                for (var dy = -1; dy <= 1; dy++)
                {
                    for (var dx = -1; dx <= 1; dx++)
                    {
                        var sx = Math.Clamp(value: x + dx, min: 0, max: image.Width - 1);
                        var sy = Math.Clamp(value: y + dy, min: 0, max: image.Height - 1);
                        var p = image[sx, sy];
                        r += p.R * p.A;
                        g += p.G * p.A;
                        b += p.B * p.A;
                        a += p.A;
                        n++;
                    }
                }

                blurred[x, y] = a == 0
                    ? Rgba.Transparent
                    : new Rgba(R: (byte)(r / a), G: (byte)(g / a), B: (byte)(b / a), A: (byte)(a / n));
            }
        }

        return blurred;
    }

    public static int DistinctOpaqueColors(RgbaImage image) =>
        image.Pixels.Where(p => p.A != 0).Distinct().Count();
}
