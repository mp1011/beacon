namespace Beacon.Web.Tests.Commands.Rendering;

public class MapHeatColorTests
{
    private static Color Heat(byte r, byte g, byte b, byte a = 255) => new MapHeatColor().Execute(new Color(r, g, b, a));

    private static int Brightness(Color color) => color.R + color.G + color.B;

    [Fact]
    public void BlackAndWhiteBecomeTheEndsOfTheRamp()
    {
        Assert.Equal(expected: MapHeatColor.Ramp[0], actual: Heat(r: 0, g: 0, b: 0));
        Assert.Equal(expected: MapHeatColor.Ramp[^1], actual: Heat(r: 255, g: 255, b: 255));
    }

    [Fact]
    public void AlphaIsKept() => Assert.Equal(expected: 0, actual: Heat(r: 10, g: 20, b: 30, a: 0).A);

    [Fact]
    public void ABrighterColourMapsFurtherAlongTheRamp()
    {
        var dark = Heat(r: 40, g: 40, b: 40);
        var middle = Heat(r: 128, g: 128, b: 128);
        var light = Heat(r: 220, g: 220, b: 220);

        Assert.True(Brightness(dark) < Brightness(middle));
        Assert.True(Brightness(middle) < Brightness(light));
    }

    [Fact]
    public void GreenCountsAsBrighterThanBlue() =>
        Assert.True(Brightness(Heat(r: 0, g: 255, b: 0)) > Brightness(Heat(r: 0, g: 0, b: 255)));
}
