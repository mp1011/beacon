namespace Beacon.Core.Tests.Commands.Behavior;

public class CanJawBatBiteTests
{
    private readonly TileMap _map = TestTileMaps.Open();
    private readonly Player _player = new();
    private readonly JawBat _jawBat = new();

    public CanJawBatBiteTests()
    {
        _jawBat.Sprite.Sheets = [TestSpriteSheets.FlyingAndBiting()];
        BatAt(right: 0, up: _player.Height + TileMap.TileSize / 2);
    }

    [Fact]
    public void BitesFromCloseAboveThePlayersHead()
    {
        Assert.True(Can());
    }

    [Theory]
    [InlineData(1)]
    [InlineData(-1)]
    public void DoesNotBiteFromTooFarToTheSide(int side)
    {
        BatAt(right: side * (JawBatTuning.BiteRange + 1), up: _player.Height + 1);

        Assert.False(Can());
    }

    [Fact]
    public void DoesNotBiteFromTooHigh()
    {
        BatAt(right: 0, up: _player.Height + JawBatTuning.BiteRange);

        Assert.False(Can());
    }

    [Fact]
    public void DoesNotBiteUntilItIsAboveThePlayersHead()
    {
        BatAt(right: TileMap.TileSize, up: _player.Height / 2);

        Assert.False(Can());
    }

    [Fact]
    public void DoesNotBiteWhileStillTouchingThePlayer()
    {
        BatAt(right: 0, up: _player.Height + 1);

        Assert.False(Can());
    }

    [Fact]
    public void DoesNotBiteThroughAWall()
    {
        _player.Position.Y = 4 * TileMap.TileSize;
        BatAt(right: 0, up: _player.Height + TileMap.TileSize);
        _map.SetSolid(x: 0, y: (_player.BoxTop - 1) / TileMap.TileSize);

        Assert.False(Can());
    }

    [Fact]
    public void DoesNotBiteWithoutAnAttackAnimation()
    {
        _jawBat.Sprite.Sheets = [TestSpriteSheets.Flying()];

        Assert.False(Can());
    }

    private void BatAt(int right, int up)
    {
        _jawBat.Position.X = _player.Position.X + right;
        _jawBat.Position.Y = _player.Position.Y - up;
    }

    private bool Can() => new CanJawBatBite(_player, new CheckLineOfSight(_map.TypeFinder())).Execute(_jawBat);
}
