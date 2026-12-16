namespace Beacon.Core.Tests.Commands.Behavior;

public class FindDarkLevelTests
{
    private const int Width = TestDarkLevels.BandWidth;

    private readonly DarkLevelBands _bands = TestDarkLevels.Bands();

    [Theory]
    [InlineData(0, 0)]
    [InlineData(Width, 0)]
    [InlineData(Width + 1, 1)]
    [InlineData(2 * Width, 1)]
    [InlineData(2 * Width + 5, 2)]
    [InlineData(3 * Width, 2)]
    [InlineData(3 * Width + 1, 3)]
    [InlineData(4 * Width, 3)]
    [InlineData(4 * Width + 1, 4)]
    [InlineData(5 * Width, 4)]
    [InlineData(5 * Width + 1, 5)]
    [InlineData(20 * Width, 5)]
    public void TheLevelIsTheFirstBandReachingTheTilesLightDistance(int x, int level)
    {
        var found = TestDarkLevels.Finder(_bands).Execute(new TileCoordinate(X: x, Y: 0));

        Assert.Equal(expected: (level, _bands.Bands[level]), actual: found);
    }

    [Fact]
    public void BeyondEveryBoundTheLastBandHolds()
    {
        _bands.Bands.RemoveRange(index: 2, count: _bands.Bands.Count - 2);

        var found = TestDarkLevels.Finder(_bands).Execute(new TileCoordinate(X: 5 * Width, Y: 0));

        Assert.Equal(expected: (1, _bands.Bands[1]), actual: found);
    }

    [Fact]
    public void WithoutBandsTheLevelIsZeroWithNoBand()
    {
        var found = TestDarkLevels.Finder(new DarkLevelBands()).Execute(new TileCoordinate(X: 3, Y: 0));

        Assert.Equal(expected: (0, null), actual: found);
    }
}
