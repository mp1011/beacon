namespace Beacon.PixelSnap.Commands.Cli;

/// <summary>Writes <c>.pixels.png</c>, and with --debug the <c>.grid.png</c> overlay, next to the input.</summary>
public sealed class WritePixelSnapOutputs(
    NameOutputPath nameOutputPath,
    SaveRgbaImage saveRgbaImage,
    DrawGridOverlay drawGridOverlay)
{
    public SnapOutputs Execute(RgbaImage source, SnapResult result, PixelSnapOptions options)
    {
        var pixelsPath = nameOutputPath.Execute(options.InputPath, NameOutputPath.PixelsSuffix);
        saveRgbaImage.Execute(result.ArtPixels, pixelsPath);

        if (!options.Debug)
        {
            return new SnapOutputs(pixelsPath, null);
        }

        var gridPath = nameOutputPath.Execute(options.InputPath, NameOutputPath.GridSuffix);
        saveRgbaImage.Execute(drawGridOverlay.Execute(source, result.Chosen.Grid), gridPath);
        return new SnapOutputs(pixelsPath, gridPath);
    }
}
