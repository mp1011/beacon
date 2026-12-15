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
        _bite = new JawBatBiteBehavior(new SensePlayer(_player));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(-1)]
    public void StartsWithAHopAndItsJawsOpeningAtThePlayer(int side)
    {
        _player.Position.X = side * TileMap.TileSize;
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
    public void SteersTowardsThePlayerWithoutLiftingItself()
    {
        _bite.OnStateEnter(_jawBat);
        _jawBat.Velocity.Y = 100;
        _player.Position.X = -TileMap.TileSize;

        _bite.OnStateUpdate(_jawBat);

        Assert.Equal(expected: -JawBatTuning.BitingSpeed, actual: _jawBat.Velocity.X);
        Assert.Equal(expected: 100, actual: _jawBat.Velocity.Y);
        Assert.True(_jawBat.FacingLeft);
    }
}
