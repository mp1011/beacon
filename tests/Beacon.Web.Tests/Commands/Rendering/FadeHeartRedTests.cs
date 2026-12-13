namespace Beacon.Web.Tests.Commands.Rendering;

public class FadeHeartRedTests
{
    private readonly FadeHeartRed _fade = new(new ShadeColor());
    private readonly Color _red = new(r: 200, g: 50, b: 40, a: 255);

    [Fact]
    public void AHeartMissingNothingKeepsItsRed() =>
        Assert.Equal(expected: _red, actual: _fade.Execute(color: _red, missingHitpoints: 0));

    [Fact]
    public void RedFadesInProportionToTheMissingHitpoints() =>
        Assert.Equal(
            expected: new Color(r: 100, g: 25, b: 20, a: 255),
            actual: _fade.Execute(color: _red, missingHitpoints: PlayerVitals.HitpointsPerHeart / 2)
        );

    [Fact]
    public void RedIsBlackOnceEveryHitpointIsMissing() =>
        Assert.Equal(
            expected: new Color(r: 0, g: 0, b: 0, a: 255),
            actual: _fade.Execute(color: _red, missingHitpoints: PlayerVitals.HitpointsPerHeart)
        );

    [Theory]
    [InlineData(250, 235, 190, 255)]
    [InlineData(10, 15, 40, 255)]
    [InlineData(0, 0, 0, 0)]
    public void OtherColoursAreKept(int r, int g, int b, int a)
    {
        var color = new Color(r, g, b, a);

        Assert.Equal(expected: color, actual: _fade.Execute(color, missingHitpoints: 5));
    }
}
