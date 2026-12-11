namespace Beacon.PixelSnap.Commands.Tiles;

/// <summary>
/// The source over a dark backdrop with each tile's interior outlined and its art pixel grid drawn inside, to check
/// a layout by eye.
/// </summary>
public sealed class DrawTileOverlay
{
    public static readonly Rgba InteriorColor = new(R: 0, G: 255, B: 255, A: 255);

    public RgbaImage Execute(RgbaImage source, IReadOnlyList<TileInterior> interiors, int tileSize)
    {
        var overlay = new RgbaImage(source.Width, source.Height);
        for (var i = 0; i < source.Pixels.Length; i++)
        {
            overlay.Pixels[i] = DrawGridOverlay.OverBackdrop(source.Pixels[i]);
        }

        foreach (var interior in interiors)
        {
            var (left, right) = (Pixel(interior.Left), Pixel(interior.Left + interior.Width) - 1);
            var (top, bottom) = (Pixel(interior.Top), Pixel(interior.Top + interior.Height) - 1);
            for (var k = 1; k < tileSize; k++)
            {
                var x = Pixel(interior.Left + k * interior.Width / tileSize);
                var y = Pixel(interior.Top + k * interior.Height / tileSize);
                Fill(image: overlay, left: x, top, right: x, bottom, DrawGridOverlay.LineColor);
                Fill(image: overlay, left, top: y, right, bottom: y, DrawGridOverlay.LineColor);
            }

            Fill(image: overlay, left, top, right: left, bottom, InteriorColor);
            Fill(image: overlay, left: right, top, right, bottom, InteriorColor);
            Fill(image: overlay, left, top, right, bottom: top, InteriorColor);
            Fill(image: overlay, left, top: bottom, right, bottom, InteriorColor);
        }

        return overlay;
    }

    private static int Pixel(double position) => (int)Math.Round(value: position, mode: MidpointRounding.AwayFromZero);

    private static void Fill(RgbaImage image, int left, int top, int right, int bottom, Rgba color)
    {
        for (var y = top; y <= bottom; y++)
        {
            for (var x = left; x <= right; x++)
            {
                image[x, y] = color;
            }
        }
    }
}
