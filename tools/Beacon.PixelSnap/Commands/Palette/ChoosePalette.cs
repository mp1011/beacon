namespace Beacon.PixelSnap.Commands.Palette;

/// <summary>
/// The smallest palette (up to <see cref="MaxColors"/>) whose RMS error is within the tolerance; the
/// <see cref="MaxColors"/> palette when none is.
/// </summary>
public sealed class ChoosePalette(QuantizePalette quantizePalette)
{
    public const int MaxColors = 64;

    public QuantizedImage Execute(RgbaImage image, double tolerance)
    {
        for (var colors = 1; ; colors++)
        {
            var quantized = quantizePalette.Execute(image, colors);
            if (quantized.Error <= tolerance || colors == MaxColors)
            {
                return quantized;
            }
        }
    }
}
