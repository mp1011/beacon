namespace Beacon.Web.Tests.Commands.Rendering;

public class ShadeColorTests
{
    private static readonly Color Original = new(200, 100, 50, 255);

    private static Color Shade(float brightness) => new ShadeColor().Execute(Original, brightness);

    [Fact]
    public void FullBrightnessKeepsTheOriginalColour() => Assert.Equal(Original, Shade(1f));

    [Fact]
    public void ZeroBrightnessIsBlackWithTheSameAlpha() => Assert.Equal(new Color(0, 0, 0, 255), Shade(0f));

    [Fact]
    public void PartialBrightnessScalesEachChannelAndRounds() => Assert.Equal(new Color(100, 50, 25, 255), Shade(0.5f));

    [Fact]
    public void BrightnessOutsideZeroToOneIsClamped()
    {
        Assert.Equal(Original, Shade(1.5f));
        Assert.Equal(new Color(0, 0, 0, 255), Shade(-1f));
    }
}
