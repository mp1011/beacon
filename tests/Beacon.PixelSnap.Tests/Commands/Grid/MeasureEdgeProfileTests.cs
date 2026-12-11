namespace Beacon.PixelSnap.Tests.Commands.Grid;

public class MeasureEdgeProfileTests
{
    private readonly MeasureEdgeProfile _sut = new();

    [Fact]
    public void Columns_profile_is_strong_only_where_the_color_changes()
    {
        var image = new RgbaImage(width: 4, height: 2);
        for (var y = 0; y < 2; y++)
        {
            image[0, y] = image[1, y] = new Rgba(R: 0, G: 0, B: 0, A: 255);
            image[2, y] = image[3, y] = new Rgba(R: 100, G: 0, B: 0, A: 255);
        }

        var profile = _sut.Execute(image, ProfileAxis.X);

        Assert.Equal(expected: 4, actual: profile.Values.Length);
        Assert.Equal(expected: 0, actual: profile.Values[1]);
        Assert.True(profile.Values[2] > 0);
        Assert.Equal(expected: 0, actual: profile.Values[3]);
        Assert.Equal(expected: profile.Values[2] / 3, actual: profile.Mean, precision: 6);
    }

    [Fact]
    public void Color_under_transparent_pixels_does_not_count()
    {
        var image = new RgbaImage(width: 1, height: 3);
        image[0, 0] = new Rgba(R: 255, G: 255, B: 255, A: 0);
        image[0, 1] = new Rgba(R: 0, G: 0, B: 0, A: 0);
        image[0, 2] = new Rgba(R: 0, G: 0, B: 0, A: 255);

        var profile = _sut.Execute(image, ProfileAxis.Y);

        Assert.Equal(expected: 3, actual: profile.Values.Length);
        Assert.Equal(expected: 0, actual: profile.Values[1]);
        Assert.True(profile.Values[2] > 0);
    }
}
