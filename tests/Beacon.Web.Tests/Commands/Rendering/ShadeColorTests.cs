namespace Beacon.Web.Tests.Commands.Rendering;

public class ShadeColorTests
{
    private static readonly Color Original = new(r: 200, g: 100, b: 50, a: 255);

    private static Color Shade(float brightness) => new ShadeColor().Execute(color: Original, brightness);

    [Fact]
    public void FullBrightnessKeepsTheOriginalColour() => Assert.Equal(expected: Original, actual: Shade(1f));

    [Fact]
    public void ZeroBrightnessIsBlackWithTheSameAlpha() => Assert.Equal(
        expected: new Color(r: 0, g: 0, b: 0, a: 255),
        actual: Shade(0f)
    );

    [Fact]
    public void PartialBrightnessScalesEachChannelAndRounds() => Assert.Equal(
        expected: new Color(r: 100, g: 50, b: 25, a: 255),
        actual: Shade(0.5f)
    );

    [Fact]
    public void BrightnessOutsideZeroToOneIsClamped()
    {
        Assert.Equal(expected: Original, actual: Shade(1.5f));
        Assert.Equal(expected: new Color(r: 0, g: 0, b: 0, a: 255), actual: Shade(-1f));
    }
}
