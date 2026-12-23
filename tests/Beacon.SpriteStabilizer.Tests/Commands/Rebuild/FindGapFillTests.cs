namespace Beacon.SpriteStabilizer.Tests.Commands.Rebuild;

public class FindGapFillTests
{
    private static RecipePart Part(IReadOnlySet<PixelPoint> mask, PixelPoint offset) =>
        new(Name: "part", mask, AttachedTo: null, Offsets: [offset]);

    [Theory]
    [InlineData(1, 0, 1, 0)]
    [InlineData(2, 0, 2, 0)]
    [InlineData(-1, 0, 0, 1)]
    [InlineData(0, 0, 0, 0)]
    public void Only_the_side_facing_the_neighbor_is_bridged(int dx, int dy, int bridged, int emptied)
    {
        var body = Part(TextSprite.Mask(x: 0, y: 0, width: 3, height: 1), offset: new PixelPoint(X: 0, Y: 0));
        var knife = Part(TextSprite.Mask(x: 3, y: 0, width: 4, height: 1), offset: new PixelPoint(X: dx, Y: dy));

        var fill = new FindGapFill().Execute(part: knife, neighbor: body, frame: 0);

        Assert.Equal(expected: bridged, actual: fill.Bridged.Count);
        Assert.Equal(expected: emptied, actual: fill.Emptied.Count);
    }

    [Fact]
    public void Parts_moving_together_uncover_nothing()
    {
        var move = new PixelPoint(X: 1, Y: 1);
        var fill = new FindGapFill().Execute(
            part: Part(TextSprite.Mask(x: 3, y: 0, width: 2, height: 2), offset: move),
            neighbor: Part(TextSprite.Mask(x: 0, y: 0, width: 3, height: 2), offset: move),
            frame: 0
        );

        Assert.Empty(fill.Bridged);
        Assert.Empty(fill.Emptied);
    }
}
