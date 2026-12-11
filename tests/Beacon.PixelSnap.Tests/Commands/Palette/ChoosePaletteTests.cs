namespace Beacon.PixelSnap.Tests.Commands.Palette;

public class ChoosePaletteTests
{
    private readonly ChoosePalette _sut = new(new QuantizePalette());

    [Fact]
    public void Picks_the_smallest_palette_within_tolerance()
    {
        var random = new Random(5);
        var image = new RgbaImage(width: 30, height: 30);
        for (var i = 0; i < image.Pixels.Length; i++)
        {
            var p = SyntheticArt.Palette[i % SyntheticArt.Palette.Length];
            byte Nudge(byte v) => (byte)Math.Clamp(value: v + random.Next(minValue: -2, maxValue: 3), min: 0, max: 255);
            image.Pixels[i] = new Rgba(R: Nudge(p.R), G: Nudge(p.G), B: Nudge(p.B), A: 255);
        }

        var result = _sut.Execute(image, tolerance: 4);

        Assert.Equal(expected: 5, actual: result.PaletteSize);
    }

    [Fact]
    public void A_zero_tolerance_keeps_up_to_the_maximum()
    {
        var image = new RgbaImage(width: 100, height: 1);
        for (var i = 0; i < 100; i++)
        {
            image.Pixels[i] = new Rgba(R: (byte)(i * 2), G: (byte)(255 - i * 2), B: (byte)i, A: 255);
        }

        Assert.Equal(expected: ChoosePalette.MaxColors, actual: _sut.Execute(image, tolerance: 0).PaletteSize);
    }
}
