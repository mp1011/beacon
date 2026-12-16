namespace Beacon.WorldMapEditor.Commands.Viewing;

/// <summary>
/// Multiplies the scale by a factor, keeping the world position under the anchor in place, between the whole-world fit
/// and <see cref="MaxScale"/>. Zooming all the way out re-centres the world.
/// </summary>
public sealed class ZoomView
{
    public const double MaxScale = 64;

    public void Execute(WorldView view, Size canvas, WorldTiles world, Point anchor, double factor)
    {
        var fit = FitWorldView.Scale(canvas, world);
        var scale = Math.Clamp(value: view.Scale * factor, min: fit, max: MaxScale);
        var x = view.WorldX(anchor.X);
        var y = view.WorldY(anchor.Y);
        view.Scale = scale;
        view.Fitted = scale <= fit;
        view.Left = view.Fitted ? (world.Width - canvas.Width / scale) / 2 : x - anchor.X / scale;
        view.Top = view.Fitted ? world.TopY + (world.Height - canvas.Height / scale) / 2 : y - anchor.Y / scale;
    }
}
