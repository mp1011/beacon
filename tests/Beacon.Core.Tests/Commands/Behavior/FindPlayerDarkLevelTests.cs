namespace Beacon.Core.Tests.Commands.Behavior;

public class FindPlayerDarkLevelTests
{
    private readonly Player _player = new();

    private int Level() => new FindPlayerDarkLevel(
        _player,
        findDarkLevel: TestDarkLevels.Finder(TestDarkLevels.Bands())
    ).Execute();

    [Theory]
    [InlineData(TestDarkLevels.BandWidth, 0)]
    [InlineData(TestDarkLevels.BandWidth + 1, 1)]
    public void UsesTheTileHoldingTheOriginToItsLastPixel(int tile, int level)
    {
        _player.Position.X = (tile + 1) * TileMap.TileSize - 1;
        _player.Position.Y = TileMap.TileSize - 1;

        Assert.Equal(expected: level, actual: Level());
    }

    [Fact]
    public void AnOriginLeftOfTheMapsZeroRoundsDownToItsTile()
    {
        _player.Position.X = -TestDarkLevels.BandWidth * TileMap.TileSize - 1;

        Assert.Equal(expected: 1, actual: Level());
    }
}
