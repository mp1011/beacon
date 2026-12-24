namespace Beacon.TileMaker.Commands.Drawing;

public sealed class DrawStroke
{
    /// <summary>
    /// Draws a one pixel wide line with the pen, both ends included. Pixels outside the image are skipped. Returns false if there
    /// is no pen.
    /// </summary>
    public bool Execute(TileCanvas canvas, Point from, Point to)
    {
        if (canvas.Pen is not { } pen) return false;
        var image = new Rectangle(location: Point.Empty, size: canvas.Image.Size);
        var steps = Math.Max(Math.Abs(to.X - from.X), Math.Abs(to.Y - from.Y));
        for (var step = 0; step <= steps; step++)
        {
            var along = steps == 0 ? 0 : step / (double)steps;
            var pixel = new Point(
                x: Convert.ToInt32(from.X + (to.X - from.X) * along),
                y: Convert.ToInt32(from.Y + (to.Y - from.Y) * along)
            );
            if (image.Contains(pixel)) canvas.Image.SetPixel(pixel.X, pixel.Y, color: pen);
        }
        return true;
    }
}
