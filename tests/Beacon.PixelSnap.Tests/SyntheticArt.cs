namespace Beacon.PixelSnap.Tests;

/// <summary>
/// Builds test images: small pixel art, and that art upscaled the way an image generator draws it (a fractional
/// pixel size, an offset, softened edges and noise). Seeded, so every run builds the same images.
/// </summary>
public static class SyntheticArt
{
    public static readonly Rgba[] Palette =
    [
        new(20, 110, 120, 255),
        new(200, 50, 40, 255),
        new(240, 230, 200, 255),
        new(110, 70, 40, 255),
        new(30, 30, 40, 255),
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
            var artY = Math.Clamp((int)Math.Floor((y + 0.5 - offsetY) / pixelSize), 0, art.Height - 1);
            for (var x = 0; x < width; x++)
            {
                var artX = Math.Clamp((int)Math.Floor((x + 0.5 - offsetX) / pixelSize), 0, art.Width - 1);
                sharp[x, y] = art[artX, artY];
            }
        }

        var soft = soften ? Blur(sharp) : sharp;
        var random = new Random(seed);
        var noisy = new RgbaImage(width, height);
        for (var i = 0; i < soft.Pixels.Length; i++)
        {
            var p = soft.Pixels[i];
            byte Jitter(byte value) => (byte)Math.Clamp(value + random.Next(-noise, noise + 1), 0, 255);
            noisy.Pixels[i] = p.A == 0 ? new Rgba(0, 0, 0, (byte)random.Next(0, 2)) : new Rgba(Jitter(p.R), Jitter(p.G), Jitter(p.B), p.A);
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
                        var sx = Math.Clamp(x + dx, 0, image.Width - 1);
                        var sy = Math.Clamp(y + dy, 0, image.Height - 1);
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
                    : new Rgba((byte)(r / a), (byte)(g / a), (byte)(b / a), (byte)(a / n));
            }
        }

        return blurred;
    }

    public static int DistinctOpaqueColors(RgbaImage image) =>
        image.Pixels.Where(p => p.A != 0).Distinct().Count();
}
