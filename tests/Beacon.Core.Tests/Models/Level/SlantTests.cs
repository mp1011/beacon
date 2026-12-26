namespace Beacon.Core.Tests.Models.Level;

public class SlantTests
{
    [Theory]
    [InlineData(0.0, 1.0)]
    [InlineData(1.0, 0.0)]
    [InlineData(0.0, 0.5)]
    [InlineData(0.67, 0.33)]
    [InlineData(0.4, 0.4)]
    public void TheLineRunsFromEdgeToEdgeByAtMostAPixelAColumn(double left, double right)
    {
        var slant = new Slant(LeftY: left, RightY: right);
        var columns = Enumerable.Range(start: 0, count: TileMap.TileSize).ToList();
        List<int> floor = [slant.LeftEdge, .. columns.Select(slant.FloorAt), slant.RightEdge];
        List<int> ceiling = [slant.LeftEdge, .. columns.Select(slant.CeilingAt), slant.RightEdge];

        Assert.InRange(actual: LargestStep(floor), low: 0, high: 1);
        Assert.InRange(actual: LargestStep(ceiling), low: 0, high: 1);
    }

    private static int LargestStep(List<int> heights) =>
        heights.Zip(heights.Skip(1)).Max(pair => Math.Abs(pair.Second - pair.First));

    [Fact]
    public void AnEdgeIsAtTheBottomForZeroAndTheTopForOne()
    {
        var slant = new Slant(LeftY: 0, RightY: 1);

        Assert.Equal(expected: (TileMap.TileSize, 0), actual: (slant.LeftEdge, slant.RightEdge));
    }
}
