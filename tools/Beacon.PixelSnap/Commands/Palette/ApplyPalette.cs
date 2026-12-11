namespace Beacon.PixelSnap.Commands.Palette;

/// <summary>The palette the options ask for: automatic (null), none (0) or a fixed size.</summary>
public sealed class ApplyPalette(ChoosePalette choosePalette, QuantizePalette quantizePalette)
{
    public QuantizedImage Execute(RgbaImage image, int? colors, double tolerance) => colors switch
    {
        null => choosePalette.Execute(image, tolerance),
        0 => new QuantizedImage(
            image,
            PaletteSize: image.Pixels.Where(p => p.A != 0).Distinct().Count(),
            Error: 0
        ),
        var count => quantizePalette.Execute(image, colors: count.Value),
    };
}
