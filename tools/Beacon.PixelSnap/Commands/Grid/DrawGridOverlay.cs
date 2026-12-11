namespace Beacon.PixelSnap.Commands.Grid;

/// <summary>
/// The source over a dark backdrop with the grid lines drawn on it, to check a grid by eye. A line at boundary
/// <c>c</c> is drawn on source pixel <c>round(c)</c>, the first pixel of the cell it starts.
/// </summary>
public sealed class DrawGridOverlay
{
    public static readonly Rgba Backdrop = new(R: 32, G: 32, B: 32, A: 255);
    public static readonly Rgba LineColor = new(R: 255, G: 0, B: 255, A: 255);

    public RgbaImage Execute(RgbaImage source, PixelGrid grid)
    {
        var overlay = new RgbaImage(source.Width, source.Height);
        for (var i = 0; i < source.Pixels.Length; i++)
        {
            overlay.Pixels[i] = OverBackdrop(source.Pixels[i]);
        }

        foreach (var x in Lines(grid.OffsetX, grid.PixelSize, length: source.Width))
        {
            for (var y = 0; y < source.Height; y++)
            {
                overlay[x, y] = LineColor;
            }
        }

        foreach (var y in Lines(grid.OffsetY, grid.PixelSize, length: source.Height))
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
            var line = (int)Math.Round(value: offset + k * size, mode: MidpointRounding.AwayFromZero);
            if (line >= length)
            {
                yield break;
            }

            yield return line;
        }
    }

    internal static Rgba OverBackdrop(Rgba p)
    {
        byte Blend(byte top, byte bottom) => (byte)((top * p.A + bottom * (255 - p.A) + 127) / 255);
        return new Rgba(
            R: Blend(top: p.R, bottom: Backdrop.R),
            G: Blend(top: p.G, bottom: Backdrop.G),
            B: Blend(top: p.B, bottom: Backdrop.B),
            A: 255
        );
    }
}
