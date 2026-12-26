namespace Beacon.Core.Tests.Commands.Level;

public class IsSlantBrokenTests
{
    private static readonly TileShape Empty = new(TileType.Empty);

    private static TileShape Shape(TileType type, double left, double right) =>
        new(type, new Slant(LeftY: left, RightY: right));

    /// <summary>Checks a tile and its neighbours, and the same picture mirrored.</summary>
    private static void AssertBroken(bool expected, TileShape tile, TileShape left, TileShape right)
    {
        static TileShape Mirror(TileShape shape) =>
            shape with { Slant = new Slant(LeftY: shape.Slant.RightY, RightY: shape.Slant.LeftY) };

        var find = new IsSlantBroken();
        Assert.Equal(expected, actual: find.Execute(tile, left, right));
        Assert.Equal(expected, actual: find.Execute(tile: Mirror(tile), left: Mirror(right), right: Mirror(left)));
    }

    [Theory]
    [InlineData(TileType.SlantFloor)]
    [InlineData(TileType.SlantFloorPlatform)]
    [InlineData(TileType.SlantCeiling)]
    public void SidesAtTheTopOrBottomNeedNothingBesideThem(TileType type)
    {
        foreach (var beside in new[] { Empty, new(TileType.Solid), Shape(type, left: 0.5, right: 0.5) })
        {
            AssertBroken(expected: false, tile: Shape(type, left: 0, right: 1), left: beside, right: beside);
        }
    }

    [Theory]
    [InlineData(TileType.Empty)]
    [InlineData(TileType.Solid)]
    [InlineData(TileType.Platform)]
    public void ASidePartwayUpIsBrokenBesideATileThatIsNotSlanted(TileType beside)
    {
        foreach (var type in new[] { TileType.SlantFloor, TileType.SlantFloorPlatform, TileType.SlantCeiling })
        {
            var tile = Shape(type, left: 0, right: 0.5);

            AssertBroken(expected: true, tile, left: Empty, right: new TileShape(beside));
        }
    }

    [Theory]
    [InlineData(TileType.SlantFloor, 0.5, false)]
    [InlineData(TileType.SlantFloorPlatform, 0.5, false)]
    [InlineData(TileType.SlantFloor, 0.75, true)]
    [InlineData(TileType.SlantFloor, 0, true)]
    [InlineData(TileType.SlantCeiling, 0.5, true)]
    public void ASidePartwayUpMustGoOnInTheSameKindAtTheSameHeight(TileType neighbour, double height, bool broken)
    {
        var tile = Shape(TileType.SlantFloor, left: 0, right: 0.5);

        AssertBroken(expected: broken, tile, left: Empty, right: Shape(type: neighbour, left: height, right: 1));
    }

    [Fact]
    public void ATileThatIsNotSlantedIsNeverBroken() =>
        AssertBroken(expected: false, tile: new TileShape(TileType.Solid), left: Empty, right: Empty);
}
