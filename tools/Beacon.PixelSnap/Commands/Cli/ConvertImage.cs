namespace Beacon.PixelSnap.Commands.Cli;

/// <summary>Snaps an image on one grid, writes the outputs and reports them.</summary>
public sealed class ConvertImage(
    SnapToArtPixels snapToArtPixels,
    DrawGridOverlay drawGridOverlay,
    WritePixelSnapOutputs writePixelSnapOutputs,
    FormatReport formatReport)
{
    public Conversion Execute(RgbaImage source, PixelSnapOptions options)
    {
        var result = snapToArtPixels.Execute(source, options);
        var outputs = writePixelSnapOutputs.Execute(
            options.InputPath,
            artPixels: result.ArtPixels,
            overlay: options.Debug ? drawGridOverlay.Execute(source, result.Chosen.Grid) : null
        );
        return new Conversion(Report: formatReport.Execute(source, result, outputs), Error: null);
    }
}
