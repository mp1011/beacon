namespace Beacon.TileMaker.Commands.Drawing;

public sealed class PickColor
{
    /// <summary>Makes the color of a pixel the pen. Returns false, keeping the pen, if the pixel is outside the image.</summary>
    public bool Execute(TileCanvas canvas, Point pixel)
    {
        if (!new Rectangle(location: Point.Empty, size: canvas.Image.Size).Contains(pixel)) return false;
        var color = canvas.Image.GetPixel(pixel.X, pixel.Y);
        canvas.Pen = color.A == 0 ? TileCanvas.Transparent : color;
        return true;
    }
}
