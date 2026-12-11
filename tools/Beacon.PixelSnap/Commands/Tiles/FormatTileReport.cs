namespace Beacon.PixelSnap.Commands.Tiles;

/// <summary>The text a tile sheet run prints: what it wrote, each tile's interior and the palette.</summary>
public sealed class FormatTileReport
{
    public string Execute(RgbaImage source, TileSheetResult result, SnapOutputs outputs)
    {
        var report = new StringBuilder();
        report.AppendLine(
            $"Wrote {outputs.PixelsPath}: {result.ArtPixels.Width}x{result.ArtPixels.Height} art pixels from a {source.Width}x{source.Height} source.");
        report.AppendLine("Tile interiors in the source, as (column,row) left,top widthxheight:");
        foreach (var row in result.Interiors.GroupBy(i => i.Row))
        {
            report.AppendLine("  " + string.Join(
                separator: "; ",
                values: row.Select(i => $"({i.Column},{i.Row}) {N(i.Left)},{N(i.Top)} {N(i.Width)}x{N(i.Height)}")
            ));
        }

        report.AppendLine($"Palette: {result.PaletteSize} colors, RMS error {N(result.PaletteError)}.");
        if (outputs.GridPath is not null)
        {
            report.AppendLine($"Grid overlay: {outputs.GridPath}");
        }

        report.AppendLine(
            "Interiors should stop just inside the separator lines (--debug); change the palette with --colors or " +
            "--tolerance.");
        return report.ToString();
    }

    private static string N(double value) => value.ToString(format: "0.##", provider: CultureInfo.InvariantCulture);
}
