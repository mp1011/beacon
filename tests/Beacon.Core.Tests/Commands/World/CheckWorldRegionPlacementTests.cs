namespace Beacon.Core.Tests.Commands.World;

public class CheckWorldRegionPlacementTests
{
    private static readonly WorldRegion[] Taken =
        [new(Name: "taken", Bounds: new Rectangle(x: 0, y: 0, width: 20, height: 20))];

    private static string? Check(Rectangle bounds, int index = -1) =>
        new CheckWorldRegionPlacement().Execute(regions: Taken, bounds, index);

    [Theory]
    [InlineData(TileRegion.MinSize, TileRegion.MinSize, true)]
    [InlineData(TileRegion.MaxSize, TileRegion.MaxSize, true)]
    [InlineData(TileRegion.MinSize - 1, TileRegion.MinSize, false)]
    [InlineData(TileRegion.MinSize, TileRegion.MinSize - 1, false)]
    [InlineData(TileRegion.MaxSize + 1, TileRegion.MinSize, false)]
    [InlineData(TileRegion.MinSize, TileRegion.MaxSize + 1, false)]
    public void LimitsEachAxis(int width, int height, bool accepted)
    {
        var bounds = new Rectangle(x: 500, y: -500, width: width, height: height);

        Assert.Equal(expected: accepted, actual: Check(bounds) is null);
    }

    [Theory]
    [InlineData(20, 0, true)]
    [InlineData(0, 20, true)]
    [InlineData(-20, 0, true)]
    [InlineData(19, 0, false)]
    [InlineData(0, -19, false)]
    public void AllowsTouchingButNotOverlapping(int x, int y, bool accepted) =>
        Assert.Equal(expected: accepted, actual: Check(new Rectangle(x, y, width: 20, height: 20)) is null);

    [Fact]
    public void ARegionDoesNotOverlapItself() =>
        Assert.Null(Check(bounds: new Rectangle(x: 1, y: 1, width: 20, height: 20), index: 0));

    [Fact]
    public void ASecondaryRegionMayOverlap() =>
        Assert.Null(CheckSecondary(new Rectangle(x: 5, y: 5, width: 20, height: 20)));

    [Theory]
    [InlineData(1, 1, true)]
    [InlineData(TileRegion.MaxSize + 1, 4, true)]
    [InlineData(CheckWorldRegionPlacement.MaxSecondarySize, CheckWorldRegionPlacement.MaxSecondarySize, true)]
    [InlineData(0, 20, false)]
    [InlineData(20, 0, false)]
    [InlineData(CheckWorldRegionPlacement.MaxSecondarySize + 1, 20, false)]
    [InlineData(20, CheckWorldRegionPlacement.MaxSecondarySize + 1, false)]
    public void ASecondaryRegionMayBeAlmostAnySize(int width, int height, bool accepted) =>
        Assert.Equal(
            expected: accepted,
            actual: CheckSecondary(new Rectangle(x: 500, y: -500, width: width, height: height)) is null
        );

    private static string? CheckSecondary(Rectangle bounds) =>
        new CheckWorldRegionPlacement().Execute(regions: Taken, bounds, index: -1, secondary: true);
}
