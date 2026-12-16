namespace Beacon.WorldMapEditor.Tests.Commands.Generation;

public class GenerateWorldTilesTests
{
    // A peak above the sea, a shore at sea level and a sea floor below it.
    private static readonly WorldTiles World = new GenerateWorldTiles().Execute(
        settings: TestWorlds.Settings() with { Width = 3, TopY = -4, BottomY = 4 },
        surface: [-2, 0, 2]
    );

    [Fact]
    public void SpansTheWorldBounds()
    {
        Assert.Equal(expected: 3, actual: World.Width);
        Assert.Equal(expected: -4, actual: World.TopY);
        Assert.Equal(expected: 4, actual: World.BottomY);
    }

    [Theory]
    [InlineData(0, -2)]
    [InlineData(0, 3)]
    [InlineData(1, 0)]
    [InlineData(2, 2)]
    public void IsGroundAtAndBelowTheSurface(int x, int y) =>
        Assert.Equal(expected: WorldTiles.Ground, actual: World.At(x, y));

    [Theory]
    [InlineData(2, 0)]
    [InlineData(2, 1)]
    public void IsWaterAboveTheSurfaceFromSeaLevelDown(int x, int y) =>
        Assert.Equal(expected: WorldTiles.Water, actual: World.At(x, y));

    [Theory]
    [InlineData(0, -3)]
    [InlineData(1, -1)]
    [InlineData(2, -4)]
    public void IsEmptyAboveTheSurfaceAndTheSea(int x, int y) =>
        Assert.Equal(expected: WorldTiles.Empty, actual: World.At(x, y));
}
