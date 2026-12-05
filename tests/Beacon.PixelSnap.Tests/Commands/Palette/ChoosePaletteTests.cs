namespace Beacon.PixelSnap.Tests.Commands.Palette;

public class ChoosePaletteTests
{
    private readonly ChoosePalette _sut = new(new QuantizePalette());

    [Fact]
    public void Picks_the_smallest_palette_within_tolerance()
    {
        var random = new Random(5);
        var image = new RgbaImage(30, 30);
        for (var i = 0; i < image.Pixels.Length; i++)
        {
            var p = SyntheticArt.Palette[i % SyntheticArt.Palette.Length];
            byte Nudge(byte v) => (byte)Math.Clamp(v + random.Next(-2, 3), 0, 255);
            image.Pixels[i] = new Rgba(Nudge(p.R), Nudge(p.G), Nudge(p.B), 255);
        }

        var result = _sut.Execute(image, 4);

        Assert.Equal(5, result.PaletteSize);
    }

    [Fact]
    public void A_zero_tolerance_keeps_up_to_the_maximum()
    {
        var image = new RgbaImage(100, 1);
        for (var i = 0; i < 100; i++)
        {
            image.Pixels[i] = new Rgba((byte)(i * 2), (byte)(255 - i * 2), (byte)i, 255);
        }

        Assert.Equal(ChoosePalette.MaxColors, _sut.Execute(image, 0).PaletteSize);
    }
}
