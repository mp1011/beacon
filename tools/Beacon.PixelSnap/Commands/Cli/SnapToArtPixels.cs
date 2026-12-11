namespace Beacon.PixelSnap.Commands.Cli;

/// <summary>Detects (or takes) the grid, samples one pixel per cell, then reduces the palette.</summary>
public sealed class SnapToArtPixels(
    DetectPixelGrid detectPixelGrid,
    SampleArtPixels sampleArtPixels,
    ApplyPalette applyPalette)
{
    public SnapResult Execute(RgbaImage source, PixelSnapOptions options)
    {
        var candidates = detectPixelGrid.Execute(image: source, options.PixelSize, options.OffsetX, options.OffsetY);
        var chosen = candidates[0];
        var sampled = sampleArtPixels.Execute(source, chosen.Grid, options.AlphaThreshold);
        var quantized = applyPalette.Execute(image: sampled, options.Colors, options.Tolerance);

        return new SnapResult(
            ArtPixels: quantized.Image,
            chosen,
            candidates,
            quantized.PaletteSize,
            PaletteError: quantized.Error
        );
    }
}
