namespace Beacon.TileMaker.Views;

/// <summary>
/// Where a picture, repeated the same number of times each way, is drawn in a control: centred, and at a whole scale if enlarged.
/// </summary>
/// <param name="Image">The size of the picture in pixels.</param>
/// <param name="First">Where its upper left copy is drawn.</param>
public sealed record PreviewLayout(Size Image, Rectangle First)
{
    /// <summary>Null when there is no room to draw anything.</summary>
    public static PreviewLayout? Fit(Size client, Size image, int repeats)
    {
        var scale = Math.Min(
            val1: client.Width / (double)(image.Width * repeats),
            val2: client.Height / (double)(image.Height * repeats)
        );
        if (scale >= 1) scale = Math.Floor(scale);
        var width = Convert.ToInt32(image.Width * scale);
        var height = Convert.ToInt32(image.Height * scale);
        if (width < 1 || height < 1) return null;
        var left = (client.Width - width * repeats) / 2;
        var top = (client.Height - height * repeats) / 2;
        return new PreviewLayout(image, First: new Rectangle(x: left, y: top, width, height));
    }

    /// <summary>The pixel of the first copy at a position in the control; outside the image when the position is.</summary>
    public Point PixelAt(Point position) => new(
        x: PixelAlong(offset: position.X - First.Left, drawn: First.Width, pixels: Image.Width),
        y: PixelAlong(offset: position.Y - First.Top, drawn: First.Height, pixels: Image.Height)
    );

    // Rounded down, not toward zero, so that a position just before the image is not its first pixel.
    private static int PixelAlong(int offset, int drawn, int pixels) => (int)Math.Floor(offset * (double)pixels / drawn);
}
