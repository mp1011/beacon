namespace Beacon.WorldMapEditor.Commands.Viewing;

/// <summary>A dotted rectangle in the middle of the canvas, showing how much of the world one gameplay screen holds.</summary>
public sealed class DrawScreenOutline
{
    public static readonly Color OutlineColor = Color.FromArgb(alpha: 255, red: 215, green: 0, blue: 120);

    public void Execute(Graphics graphics, Size canvas, WorldView view)
    {
        var pixel = view.Scale / TileMap.TileSize;
        var width = (int)Math.Round(Camera.ViewWidth * pixel);
        var height = (int)Math.Round(Camera.ViewHeight * pixel);

        // The map is drawn offset by half a pixel, which would blur lines.
        graphics.PixelOffsetMode = PixelOffsetMode.Default;
        using var pen = new Pen(OutlineColor, width: 2) { DashStyle = DashStyle.Dot };
        graphics.DrawRectangle(
            pen,
            x: (canvas.Width - width) / 2,
            y: (canvas.Height - height) / 2,
            width,
            height
        );
    }
}
