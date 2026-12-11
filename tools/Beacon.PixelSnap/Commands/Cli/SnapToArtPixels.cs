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
        var candidates = detectPixelGrid.Execute(image: source, options.PixelSize, options.OffsetX, options.OffsetY);
        var chosen = candidates[0];
        var sampled = sampleArtPixels.Execute(source, chosen.Grid, options.AlphaThreshold);
        var quantized = options.Colors switch
        {
            null => choosePalette.Execute(image: sampled, options.Tolerance),
            0 => new QuantizedImage(
                Image: sampled,
                PaletteSize: sampled.Pixels.Where(p => p.A != 0).Distinct().Count(),
                Error: 0
            ),
            var colors => quantizePalette.Execute(image: sampled, colors.Value),
        };

        return new SnapResult(
            ArtPixels: quantized.Image,
            chosen,
            candidates,
            quantized.PaletteSize,
            PaletteError: quantized.Error
        );
    }
}
