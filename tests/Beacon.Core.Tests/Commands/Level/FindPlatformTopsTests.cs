namespace Beacon.Core.Tests.Commands.Level;

public class FindPlatformTopsTests
{
    private readonly TileMap _map = TestTileMaps.Open();

    public FindPlatformTopsTests()
    {
        // The tile at (3, 3) spans 48..64 on both axes, so its top edge is pixel row 48.
        _map.SetPlatform(x: 3, y: 3);
        _map.SetSolid(x: 4, y: 3);
    }

    [Theory]
    [InlineData(48, 49, true)]    // starting on the edge
    [InlineData(40, 49, true)]    // crossing it
    [InlineData(40, 48, false)]   // stopping short
    [InlineData(49, 60, false)]   // starting below it
    public void FindsOnlyPlatformsWhoseTopEdgeIsInTheSpan(int fromY, int toY, bool found)
    {
        var tops = _map.PlatformFinder().Execute(left: 40, width: 30, fromY, toY);

        TileCoordinate[] expected = found ? [new(X: 3, Y: 3)] : [];
        Assert.Equal(expected, actual: tops);
    }

    [Theory]
    [InlineData(36, 12, false)]   // ending at its left edge
    [InlineData(37, 12, true)]
    [InlineData(64, 12, false)]   // starting at its right edge
    [InlineData(63, 12, true)]
    public void TouchingASideIsNotOverlapping(int left, int width, bool found) =>
        Assert.Equal(expected: found, actual: _map.PlatformFinder().Execute(left, width, fromY: 48, toY: 49).Count > 0);
}
