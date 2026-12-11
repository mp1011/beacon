namespace Beacon.PixelSnap.Commands.Cli;

/// <summary>The text a run prints: what it wrote, the grid it used, runner-up grids and the palette.</summary>
public sealed class FormatReport
{
    public string Execute(RgbaImage source, SnapResult result, SnapOutputs outputs)
    {
        var grid = result.Chosen.Grid;
        var report = new StringBuilder();
        report.AppendLine(
            $"Wrote {outputs.PixelsPath}: {result.ArtPixels.Width}x{result.ArtPixels.Height} art pixels from a {source.Width}x{source.Height} source.");
        report.AppendLine(
            $"Grid: pixel size {N(grid.PixelSize)}, offset {N(grid.OffsetX)},{N(grid.OffsetY)}, score {N(result.Chosen.Score)}.");

        var others = result.Candidates.Where(c => c != result.Chosen).ToList();
        if (others.Count > 0)
        {
            report.AppendLine("Other sizes (score): " + string.Join(
                separator: ", ",
                values: others.Select(c => $"{N(c.Grid.PixelSize)} ({N(c.Score)})")
            ) + ".");
        }

        report.AppendLine($"Palette: {result.PaletteSize} colors, RMS error {N(result.PaletteError)}.");
        if (outputs.GridPath is not null)
        {
            report.AppendLine($"Grid overlay: {outputs.GridPath}");
        }

        report.AppendLine(
            "A good grid scores well above the other sizes and its overlay lines (--debug) sit on color edges; " +
            "override with --pixel-size and --offset, and the palette with --colors or --tolerance.");
        return report.ToString();
    }

    private static string N(double value) => value.ToString(format: "0.##", provider: CultureInfo.InvariantCulture);
}
