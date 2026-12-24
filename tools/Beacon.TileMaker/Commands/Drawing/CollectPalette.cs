namespace Beacon.TileMaker.Commands.Drawing;

public sealed class CollectPalette
{
    /// <summary>Every color in the image once, transparency first (present or not), then from dark to light.</summary>
    public IReadOnlyList<Color> Execute(Bitmap image)
    {
        var area = new Rectangle(location: Point.Empty, size: image.Size);
        var pixels = new int[image.Width * image.Height];
        var data = image.LockBits(rect: area, flags: ImageLockMode.ReadOnly, format: PixelFormat.Format32bppArgb);
        try
        {
            System.Runtime.InteropServices.Marshal.Copy(
                source: data.Scan0,
                destination: pixels,
                startIndex: 0,
                length: pixels.Length
            );
        }
        finally
        {
            image.UnlockBits(data);
        }
        var colors = pixels.Distinct().Select(Color.FromArgb).Where(color => color.A != 0);
        return [TileCanvas.Transparent, .. colors.OrderBy(color => color.GetBrightness()).ThenBy(color => color.GetHue())];
    }
}
