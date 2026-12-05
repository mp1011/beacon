namespace Beacon.PixelSnap.Tests.Commands.Sampling;

public class SampleArtPixelsTests
{
    private readonly SampleArtPixels _sut = new();

    [Theory]
    [InlineData(8.0)]
    [InlineData(7.5)]
    [InlineData(5.25)]
    public void Recovers_the_art_from_a_noisy_soft_upscale(double size)
    {
        var art = SyntheticArt.Art(16, 12);
        var source = SyntheticArt.Upscale(art, size, noise: 0);

        var sampled = _sut.Execute(source, new PixelGrid(size, 0, 0), 128);

        Assert.Equal(art.Width, sampled.Width);
        Assert.Equal(art.Height, sampled.Height);
        Assert.Equal(art.Pixels, sampled.Pixels);
    }

    [Fact]
    public void Noise_lands_near_the_true_color()
    {
        var art = SyntheticArt.Art(16, 12);
        var source = SyntheticArt.Upscale(art, 8, noise: 10);

        var sampled = _sut.Execute(source, new PixelGrid(8, 0, 0), 128);

        for (var i = 0; i < art.Pixels.Length; i++)
        {
            var (want, got) = (art.Pixels[i], sampled.Pixels[i]);
            Assert.Equal(want.A, got.A);
            Assert.InRange(got.R, want.R - 7, want.R + 7);
            Assert.InRange(got.G, want.G - 7, want.G + 7);
            Assert.InRange(got.B, want.B - 7, want.B + 7);
        }
    }

    [Fact]
    public void A_cell_whose_center_is_in_the_image_counts_even_when_cut_by_the_offset()
    {
        // 20 wide, size 8, offset 6: cells start at -2, 6, 14 (centers 2, 10, 18), so three columns.
        var source = new RgbaImage(20, 8);

        var sampled = _sut.Execute(source, new PixelGrid(8, 6, 0), 128);

        Assert.Equal(3, sampled.Width);
        Assert.Equal(1, sampled.Height);
    }

    [Fact]
    public void Faint_pixels_below_the_threshold_are_transparent()
    {
        var source = new RgbaImage(8, 8);
        Array.Fill(source.Pixels, new Rgba(200, 10, 10, 100));

        Assert.Equal(Rgba.Transparent, _sut.Execute(source, new PixelGrid(8, 0, 0), 128)[0, 0]);
        Assert.Equal(new Rgba(200, 10, 10, 255), _sut.Execute(source, new PixelGrid(8, 0, 0), 100)[0, 0]);
    }
}
