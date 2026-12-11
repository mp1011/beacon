namespace Beacon.PixelSnap.Models.Images;

/// <summary>An image in memory, row by row from the top-left.</summary>
public sealed class RgbaImage
{
    public RgbaImage(int width, int height)
    {
        if (width <= 0 || height <= 0)
        {
            throw new ArgumentOutOfRangeException(
                paramName: nameof(width),
                message: $"Image size must be positive, was {width}x{height}."
            );
        }

        Width = width;
        Height = height;
        Pixels = new Rgba[width * height];
    }

    public int Width { get; }

    public int Height { get; }

    public Rgba[] Pixels { get; }

    public Rgba this[int x, int y]
    {
        get => Pixels[y * Width + x];
        set => Pixels[y * Width + x] = value;
    }
}
