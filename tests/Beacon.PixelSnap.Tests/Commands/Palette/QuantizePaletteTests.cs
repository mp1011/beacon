namespace Beacon.PixelSnap.Tests.Commands.Palette;

public class QuantizePaletteTests
{
    private readonly QuantizePalette _sut = new();

    /// <summary>The synthetic palette with every channel nudged by up to +-3, plus transparent pixels.</summary>
    private static RgbaImage NoisyFiveColors()
    {
        var random = new Random(3);
        var image = new RgbaImage(width: 40, height: 30);
        for (var i = 0; i < image.Pixels.Length; i++)
        {
            if (i % 7 == 0)
            {
                continue;
            }

            var p = SyntheticArt.Palette[random.Next(SyntheticArt.Palette.Length)];
            byte Nudge(byte v) => (byte)Math.Clamp(value: v + random.Next(minValue: -3, maxValue: 4), min: 0, max: 255);
            image.Pixels[i] = new Rgba(R: Nudge(p.R), G: Nudge(p.G), B: Nudge(p.B), A: 255);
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
        var result = _sut.Execute(image: NoisyFiveColors(), colors);

        Assert.InRange(actual: SyntheticArt.DistinctOpaqueColors(result.Image), low: 1, high: colors);
        Assert.Equal(expected: SyntheticArt.DistinctOpaqueColors(result.Image), actual: result.PaletteSize);
    }

    [Fact]
    public void Five_colors_find_the_five_clusters()
    {
        var result = _sut.Execute(image: NoisyFiveColors(), colors: 5);

        Assert.True(condition: result.Error < 3, userMessage: $"error {result.Error}");
        foreach (var color in result.Image.Pixels.Where(p => p.A != 0).Distinct())
        {
            Assert.Contains(
                collection: SyntheticArt.Palette,
                filter: p =>
                    Math.Abs(p.R - color.R) <= 2 && Math.Abs(p.G - color.G) <= 2 && Math.Abs(p.B - color.B) <= 2
            );
        }
    }

    [Fact]
    public void Keeps_transparent_pixels_transparent()
    {
        var source = NoisyFiveColors();

        var result = _sut.Execute(image: source, colors: 2);

        for (var i = 0; i < source.Pixels.Length; i++)
        {
            Assert.Equal(expected: source.Pixels[i].A == 0, actual: result.Image.Pixels[i].A == 0);
        }
    }

    [Fact]
    public void An_image_with_few_colors_is_unchanged()
    {
        var art = SyntheticArt.Art(width: 10, height: 10);

        var result = _sut.Execute(image: art, colors: 16);

        Assert.Equal(expected: art.Pixels, actual: result.Image.Pixels);
        Assert.Equal(expected: 0, actual: result.Error);
    }

    [Fact]
    public void Same_input_gives_the_same_output()
    {
        Assert.Equal(
            expected: _sut.Execute(image: NoisyFiveColors(), colors: 4).Image.Pixels,
            actual: _sut.Execute(image: NoisyFiveColors(), colors: 4).Image.Pixels
        );
    }
}
