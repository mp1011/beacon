namespace Beacon.PixelSnap.Tests.Commands.Grid;

public class MeasureEdgeProfileTests
{
    private readonly MeasureEdgeProfile _sut = new();

    [Fact]
    public void Columns_profile_is_strong_only_where_the_color_changes()
    {
        var image = new RgbaImage(4, 2);
        for (var y = 0; y < 2; y++)
        {
            image[0, y] = image[1, y] = new Rgba(0, 0, 0, 255);
            image[2, y] = image[3, y] = new Rgba(100, 0, 0, 255);
        }

        var profile = _sut.Execute(image, ProfileAxis.X);

        Assert.Equal(4, profile.Values.Length);
        Assert.Equal(0, profile.Values[1]);
        Assert.True(profile.Values[2] > 0);
        Assert.Equal(0, profile.Values[3]);
        Assert.Equal(profile.Values[2] / 3, profile.Mean, 6);
    }

    [Fact]
    public void Color_under_transparent_pixels_does_not_count()
    {
        var image = new RgbaImage(1, 3);
        image[0, 0] = new Rgba(255, 255, 255, 0);
        image[0, 1] = new Rgba(0, 0, 0, 0);
        image[0, 2] = new Rgba(0, 0, 0, 255);

        var profile = _sut.Execute(image, ProfileAxis.Y);

        Assert.Equal(3, profile.Values.Length);
        Assert.Equal(0, profile.Values[1]);
        Assert.True(profile.Values[2] > 0);
    }
}
