namespace Beacon.SpriteStabilizer.Commands.Drawing;

/// <summary>Draws rows of images enlarged, side by side on a plain background.</summary>
public sealed class DrawEnlarged
{
    private const int Gap = 4;
    private const int GridSpacing = 8;

    private static readonly Rgba Background = new(R: 90, G: 90, B: 110, A: 255);
    private static readonly Rgba GapColor = new(R: 30, G: 30, B: 38, A: 255);
    private static readonly Rgba GridColor = new(R: 150, G: 150, B: 175, A: 255);

    /// <param name="rows">The images of each row, left to right.</param>
    /// <param name="scale">Screen pixels per art pixel.</param>
    /// <param name="grid">Whether to draw a line before every eighth column and row.</param>
    public RgbaImage Execute(IReadOnlyList<IReadOnlyList<RgbaImage>> rows, int scale, bool grid)
    {
        var canvas = new RgbaImage(
            width: rows.Max(row => row.Sum(image => image.Width * scale) + Gap * (row.Count - 1)),
            height: rows.Sum(row => row.Max(image => image.Height) * scale) + Gap * (rows.Count - 1)
        );
        Array.Fill(array: canvas.Pixels, value: GapColor);
        var top = 0;
        foreach (var row in rows)
        {
            var left = 0;
            foreach (var image in row)
            {
                Draw(canvas, image, left, top, scale, grid);
                left += image.Width * scale + Gap;
            }

            top += row.Max(image => image.Height) * scale + Gap;
        }

        return canvas;
    }

    private static void Draw(RgbaImage canvas, RgbaImage image, int left, int top, int scale, bool grid)
    {
        for (var y = 0; y < image.Height * scale; y++)
        {
            for (var x = 0; x < image.Width * scale; x++)
            {
                var pixel = image[x / scale, y / scale];
                var onLine = grid && (x % (GridSpacing * scale) == 0 || y % (GridSpacing * scale) == 0);
                canvas[left + x, top + y] = onLine ? GridColor : pixel.A == 0 ? Background : pixel;
            }
        }
    }
}
