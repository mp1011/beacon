namespace Beacon.PixelSnap.Tests.Commands.Palette;

public class QuantizePaletteTests
{
    private readonly QuantizePalette _sut = new();

    /// <summary>The synthetic palette with every channel nudged by up to +-3, plus transparent pixels.</summary>
    private static RgbaImage NoisyFiveColors()
    {
        var random = new Random(3);
        var image = new RgbaImage(40, 30);
        for (var i = 0; i < image.Pixels.Length; i++)
        {
            if (i % 7 == 0)
            {
                continue;
            }

            var p = SyntheticArt.Palette[random.Next(SyntheticArt.Palette.Length)];
            byte Nudge(byte v) => (byte)Math.Clamp(v + random.Next(-3, 4), 0, 255);
            image.Pixels[i] = new Rgba(Nudge(p.R), Nudge(p.G), Nudge(p.B), 255);
        }

        return image;
    }

    [Theory]
    [InlineData(1)]
    [InlineData(3)]
    [InlineData(5)]
    [InlineData(12)]
    public void Uses_at_most_the_requested_number_of_colors(int colors)
    {
        var result = _sut.Execute(NoisyFiveColors(), colors);

        Assert.InRange(SyntheticArt.DistinctOpaqueColors(result.Image), 1, colors);
        Assert.Equal(SyntheticArt.DistinctOpaqueColors(result.Image), result.PaletteSize);
    }

    [Fact]
    public void Five_colors_find_the_five_clusters()
    {
        var result = _sut.Execute(NoisyFiveColors(), 5);

        Assert.True(result.Error < 3, $"error {result.Error}");
        foreach (var color in result.Image.Pixels.Where(p => p.A != 0).Distinct())
        {
            Assert.Contains(SyntheticArt.Palette, p =>
                Math.Abs(p.R - color.R) <= 2 && Math.Abs(p.G - color.G) <= 2 && Math.Abs(p.B - color.B) <= 2);
        }
    }

    [Fact]
    public void Keeps_transparent_pixels_transparent()
    {
        var source = NoisyFiveColors();

        var result = _sut.Execute(source, 2);

        for (var i = 0; i < source.Pixels.Length; i++)
        {
            Assert.Equal(source.Pixels[i].A == 0, result.Image.Pixels[i].A == 0);
        }
    }

    [Fact]
    public void An_image_with_few_colors_is_unchanged()
    {
        var art = SyntheticArt.Art(10, 10);

        var result = _sut.Execute(art, 16);

        Assert.Equal(art.Pixels, result.Image.Pixels);
        Assert.Equal(0, result.Error);
    }

    [Fact]
    public void Same_input_gives_the_same_output()
    {
        Assert.Equal(_sut.Execute(NoisyFiveColors(), 4).Image.Pixels, _sut.Execute(NoisyFiveColors(), 4).Image.Pixels);
    }
}
