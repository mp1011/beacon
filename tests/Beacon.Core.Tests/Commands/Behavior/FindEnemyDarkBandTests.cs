namespace Beacon.Core.Tests.Commands.Behavior;

public class FindEnemyDarkBandTests
{
    private const int Width = TestDarkLevels.BandWidth;

    private readonly DarkLevelBands _bands = TestDarkLevels.Bands();
    private readonly Orc _orc = new();

    [Theory]
    [InlineData(Width, 0)]
    [InlineData(Width + 1, 1)]
    [InlineData(5 * Width + 1, 5)]
    public void TheBandIsThatOfTheTileUnderTheBoxsCentre(int x, int level)
    {
        _orc.BoxLeft = x * TileMap.TileSize + TileMap.TileSize / 2 - _orc.Width / 2;
        _orc.BoxTop = TileMap.TileSize / 2 - _orc.Height / 2;

        var band = new FindEnemyDarkBand(TestDarkLevels.Finder(_bands)).Execute(_orc);

        Assert.Same(expected: _bands.Bands[level], actual: band);
    }

    [Fact]
    public void WithoutBandsThereIsNone()
    {
        var finder = TestDarkLevels.Finder(new DarkLevelBands());

        Assert.Null(new FindEnemyDarkBand(finder).Execute(_orc));
    }
}
