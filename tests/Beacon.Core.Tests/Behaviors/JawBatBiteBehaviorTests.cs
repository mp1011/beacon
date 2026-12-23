namespace Beacon.Core.Tests.Behaviors;

public class JawBatBiteBehaviorTests
{
    private readonly Player _player = new();
    private readonly JawBat _jawBat = new();
    private readonly JawBatBiteBehavior _bite;

    public JawBatBiteBehaviorTests()
    {
        _jawBat.Sprite.Sheets = [TestSpriteSheets.FlyingAndBiting()];
        _jawBat.Sprite.Animation = EnemyAnimations.Flying;
        _bite = new JawBatBiteBehavior(new SensePlayer(_player), _player);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(-1)]
    public void StartsWithAHopAndItsJawsOpeningAtThePlayer(int side)
    {
        _player.Position.X = side * JawBatTuning.BiteRange; // far enough for its full speed
        _jawBat.AttackHitRegistered = true;

        _bite.OnStateEnter(_jawBat);

        Assert.Equal(expected: -JawBatTuning.BiteHop, actual: _jawBat.Velocity.Y);
        Assert.Equal(expected: side * JawBatTuning.BitingSpeed, actual: _jawBat.Velocity.X);
        Assert.Equal(expected: side < 0, actual: _jawBat.FacingLeft);
        Assert.Equal(expected: EnemyAnimations.Attack, actual: _jawBat.Sprite.Animation);
        Assert.Equal(expected: JawBat.BiteHoldFrame, actual: _jawBat.Sprite.HoldFrame);
        Assert.Equal(expected: JawBat.BiteFrameDuration, actual: _jawBat.Sprite.FrameDuration);
        Assert.False(_jawBat.AttackHitRegistered);
    }

    [Fact]
    public void KeepsToItsAimWhenThePlayerMoves()
    {
        _player.Position.X = JawBatTuning.BiteRange;
        _bite.OnStateEnter(_jawBat);
        var aimed = _jawBat.Velocity.X;
        _jawBat.Velocity.Y = 100;
        _player.Position.X = -TileMap.TileSize;

        _bite.OnStateUpdate(_jawBat);

        Assert.Equal(expected: (aimed, 100), actual: (_jawBat.Velocity.X, _jawBat.Velocity.Y));
        Assert.False(_jawBat.FacingLeft);
    }

    [Fact]
    public void DropsStraightOntoAPlayerBelowIt()
    {
        _player.Position.Y = 2 * TileMap.TileSize;

        _bite.OnStateEnter(_jawBat);

        Assert.Equal(expected: 0, actual: _jawBat.Velocity.X);
    }
}
