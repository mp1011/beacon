namespace Beacon.Web.Tests.Commands.Rendering;

public class RotateHueTests
{
    private static readonly Color Original = new(r: 200, g: 100, b: 50, a: 128);

    private static Color Rotate(Color color, float turns) => new RotateHue().Execute(color, turns);

    [Theory]
    [InlineData(0f)]
    [InlineData(1f)]
    public void NoTurnAndAFullTurnKeepTheColour(float turns) =>
        Assert.Equal(expected: Original, actual: Rotate(color: Original, turns));

    [Fact]
    public void AThirdOfATurnMovesEachChannelOn() => Assert.Equal(
        expected: new Color(r: 50, g: 200, b: 100, a: 128),
        actual: Rotate(color: Original, turns: 1f / 3f)
    );

    [Fact]
    public void HalfATurnGivesTheOppositeHue() => Assert.Equal(
        expected: new Color(r: 50, g: 150, b: 200, a: 128),
        actual: Rotate(color: Original, turns: 0.5f)
    );

    [Fact]
    public void GreyHasNoHueToTurn()
    {
        var grey = new Color(r: 90, g: 90, b: 90, a: 255);

        Assert.Equal(expected: grey, actual: Rotate(color: grey, turns: 0.25f));
    }
}
