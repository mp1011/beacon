namespace Beacon.PixelSnap.Commands.Grid;

/// <summary>
/// The source over a dark backdrop with the grid lines drawn on it, to check a grid by eye. A line at boundary
/// <c>c</c> is drawn on source pixel <c>round(c)</c>, the first pixel of the cell it starts.
/// </summary>
public sealed class DrawGridOverlay
{
    public static readonly Rgba Backdrop = new(32, 32, 32, 255);
    public static readonly Rgba LineColor = new(255, 0, 255, 255);

    public RgbaImage Execute(RgbaImage source, PixelGrid grid)
    {
        var overlay = new RgbaImage(source.Width, source.Height);
        for (var i = 0; i < source.Pixels.Length; i++)
        {
            overlay.Pixels[i] = OverBackdrop(source.Pixels[i]);
        }

        foreach (var x in Lines(grid.OffsetX, grid.PixelSize, source.Width))
        {
            for (var y = 0; y < source.Height; y++)
            {
                overlay[x, y] = LineColor;
            }
        }

        foreach (var y in Lines(grid.OffsetY, grid.PixelSize, source.Height))
        {
            for (var x = 0; x < source.Width; x++)
            {
                overlay[x, y] = LineColor;
            }
        }

        return overlay;
    }

    private static IEnumerable<int> Lines(double offset, double size, int length)
    {
        for (var k = 0; ; k++)
        {
            var line = (int)Math.Round(offset + k * size, MidpointRounding.AwayFromZero);
            if (line >= length)
            {
                yield break;
            }

            yield return line;
        }
    }

    private static Rgba OverBackdrop(Rgba p)
    {
        byte Blend(byte top, byte bottom) => (byte)((top * p.A + bottom * (255 - p.A) + 127) / 255);
        return new Rgba(Blend(p.R, Backdrop.R), Blend(p.G, Backdrop.G), Blend(p.B, Backdrop.B), 255);
    }
}
