namespace Beacon.AnimationEditor.Commands.Viewing;

/// <summary>
/// The largest whole-number scale that fits a region in the canvas with <see cref="Margin"/> to spare on every side,
/// centred. Whole numbers keep every sheet pixel the same size on screen; the margin leaves room to grab and drag the
/// region's edges outward.
/// </summary>
public sealed class FitFrameView
{
    public const int Margin = 32;

    public FrameView Execute(Size canvas, PixelRect region)
    {
        var width = Math.Max(1, region.Width);
        var height = Math.Max(1, region.Height);
        var scale = Math.Max(1, Math.Min((canvas.Width - 2 * Margin) / width, (canvas.Height - 2 * Margin) / height));
        var left = (canvas.Width - width * scale) / 2;
        var top = (canvas.Height - height * scale) / 2;
        return new FrameView(scale, OriginX: left - region.X * scale, OriginY: top - region.Y * scale);
    }
}
