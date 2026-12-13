namespace Beacon.RegionEditor.Commands.Viewing;

/// <summary>
/// The largest whole-number scale that fits the sheet in the canvas with <see cref="Margin"/> to spare, centred. Whole
/// numbers keep every sheet pixel the same size on screen.
/// </summary>
public sealed class FitSheetView
{
    public const int Margin = 16;

    public SheetView Execute(Size canvas, Size image)
    {
        var width = Math.Max(1, image.Width);
        var height = Math.Max(1, image.Height);
        var scale = Math.Max(1, Math.Min((canvas.Width - 2 * Margin) / width, (canvas.Height - 2 * Margin) / height));
        return new SheetView(
            scale,
            OriginX: (canvas.Width - width * scale) / 2,
            OriginY: (canvas.Height - height * scale) / 2
        );
    }
}
