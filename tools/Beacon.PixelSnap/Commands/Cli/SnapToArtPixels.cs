namespace Beacon.PixelSnap.Commands.Cli;

/// <summary>Detects (or takes) the grid, samples one pixel per cell, then reduces the palette.</summary>
public sealed class SnapToArtPixels(
    DetectPixelGrid detectPixelGrid,
    SampleArtPixels sampleArtPixels,
    ChoosePalette choosePalette,
    QuantizePalette quantizePalette)
{
    public SnapResult Execute(RgbaImage source, PixelSnapOptions options)
    {
        var candidates = detectPixelGrid.Execute(source, options.PixelSize, options.OffsetX, options.OffsetY);
        var chosen = candidates[0];
        var sampled = sampleArtPixels.Execute(source, chosen.Grid, options.AlphaThreshold);
        var quantized = options.Colors switch
        {
            null => choosePalette.Execute(sampled, options.Tolerance),
            0 => new QuantizedImage(sampled, sampled.Pixels.Where(p => p.A != 0).Distinct().Count(), 0),
            var colors => quantizePalette.Execute(sampled, colors.Value),
        };

        return new SnapResult(quantized.Image, chosen, candidates, quantized.PaletteSize, quantized.Error);
    }
}
