namespace Beacon.PixelSnap.Tests.Commands.Sampling;

public class SampleArtPixelsTests
{
    private readonly SampleArtPixels _sut = new(new SampleCells());

    [Theory]
    [InlineData(8.0)]
    [InlineData(7.5)]
    [InlineData(5.25)]
    public void Recovers_the_art_from_a_noisy_soft_upscale(double size)
    {
        var art = SyntheticArt.Art(width: 16, height: 12);
        var source = SyntheticArt.Upscale(art, pixelSize: size, noise: 0);

        var sampled = _sut.Execute(source, new PixelGrid(PixelSize: size, OffsetX: 0, OffsetY: 0), alphaThreshold: 128);

        Assert.Equal(expected: art.Width, actual: sampled.Width);
        Assert.Equal(expected: art.Height, actual: sampled.Height);
        Assert.Equal(expected: art.Pixels, actual: sampled.Pixels);
    }

    [Fact]
    public void Noise_lands_near_the_true_color()
    {
        var art = SyntheticArt.Art(width: 16, height: 12);
        var source = SyntheticArt.Upscale(art, pixelSize: 8, noise: 10);

        var sampled = _sut.Execute(source, new PixelGrid(PixelSize: 8, OffsetX: 0, OffsetY: 0), alphaThreshold: 128);

        for (var i = 0; i < art.Pixels.Length; i++)
        {
            var (want, got) = (art.Pixels[i], sampled.Pixels[i]);
            Assert.Equal(expected: want.A, actual: got.A);
            Assert.InRange(actual: got.R, low: want.R - 7, high: want.R + 7);
            Assert.InRange(actual: got.G, low: want.G - 7, high: want.G + 7);
            Assert.InRange(actual: got.B, low: want.B - 7, high: want.B + 7);
        }
    }

    [Fact]
    public void A_cell_whose_center_is_in_the_image_counts_even_when_cut_by_the_offset()
    {
        // 20 wide, size 8, offset 6: cells start at -2, 6, 14 (centers 2, 10, 18), so three columns.
        var source = new RgbaImage(width: 20, height: 8);

        var sampled = _sut.Execute(source, new PixelGrid(PixelSize: 8, OffsetX: 6, OffsetY: 0), alphaThreshold: 128);

        Assert.Equal(expected: 3, actual: sampled.Width);
        Assert.Equal(expected: 1, actual: sampled.Height);
    }

    [Fact]
    public void Faint_pixels_below_the_threshold_are_transparent()
    {
        var source = new RgbaImage(width: 8, height: 8);
        Array.Fill(array: source.Pixels, value: new Rgba(R: 200, G: 10, B: 10, A: 100));

        Assert.Equal(
            expected: Rgba.Transparent,
            actual: _sut.Execute(source, new PixelGrid(PixelSize: 8, OffsetX: 0, OffsetY: 0), alphaThreshold: 128)[0, 0]
        );
        Assert.Equal(
            expected: new Rgba(R: 200, G: 10, B: 10, A: 255),
            actual: _sut.Execute(source, new PixelGrid(PixelSize: 8, OffsetX: 0, OffsetY: 0), alphaThreshold: 100)[0, 0]
        );
    }
}
