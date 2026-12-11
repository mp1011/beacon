namespace Beacon.PixelSnap.Commands.Cli;

/// <summary>Writes <c>.pixels.png</c>, and the <c>.grid.png</c> overlay when there is one, next to the input.</summary>
public sealed class WritePixelSnapOutputs(NameOutputPath nameOutputPath, SaveRgbaImage saveRgbaImage)
{
    public SnapOutputs Execute(string inputPath, RgbaImage artPixels, RgbaImage? overlay)
    {
        var pixelsPath = nameOutputPath.Execute(inputPath, NameOutputPath.PixelsSuffix);
        saveRgbaImage.Execute(image: artPixels, pixelsPath);

        if (overlay is null)
        {
            return new SnapOutputs(pixelsPath, GridPath: null);
        }

        var gridPath = nameOutputPath.Execute(inputPath, NameOutputPath.GridSuffix);
        saveRgbaImage.Execute(image: overlay, gridPath);
        return new SnapOutputs(pixelsPath, gridPath);
    }
}
