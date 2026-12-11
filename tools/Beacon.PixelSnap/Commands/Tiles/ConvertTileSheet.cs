namespace Beacon.PixelSnap.Commands.Tiles;

/// <summary>Snaps a tile sheet, writes the outputs and reports them. Writes nothing when the layout is not found.</summary>
public sealed class ConvertTileSheet(
    SnapTileSheet snapTileSheet,
    DrawTileOverlay drawTileOverlay,
    WritePixelSnapOutputs writePixelSnapOutputs,
    FormatTileReport formatTileReport)
{
    public Conversion Execute(RgbaImage source, PixelSnapOptions options)
    {
        var snap = snapTileSheet.Execute(source, options);
        if (snap.Result is not { } result)
        {
            return new Conversion(Report: null, snap.Error);
        }

        var outputs = writePixelSnapOutputs.Execute(
            options.InputPath,
            artPixels: result.ArtPixels,
            overlay: options.Debug ? drawTileOverlay.Execute(source, result.Interiors, options.TileSize) : null
        );
        return new Conversion(Report: formatTileReport.Execute(source, result, outputs), Error: null);
    }
}
