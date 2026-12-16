namespace Beacon.Core.Tests.Commands.Movement;

public class StompEnemyTests
{
    private readonly Player _player = new();
    private readonly Orc _orc = new() { Position = { X = 100, Y = 100 } };

    /// <summary>Rests the player's box on the orc's head, their centre this far to the right of its centre.</summary>
    private void StandOnOrc(int offset = 4)
    {
        _player.BoxLeft = _orc.BoxCentreX - _player.Width / 2 + offset;
        _player.BoxTop = _orc.BoxTop - _player.Height;
        _player.Collision.IsGrounded = true;
    }

    private void Stomp() => new StompEnemy(_player, damageEnemy: TestDamage.Unscaled()).Execute(_orc);

    private void AssertNotBounced()
    {
        Assert.Equal(expected: 0, actual: _player.StompBounceDirection);
        Assert.Equal(expected: 0, actual: _player.Velocity.Y);
        Assert.Equal(expected: _orc.MaxHealth, actual: _orc.Health);
    }

    [Theory]
    [InlineData(4, 1)]
    [InlineData(-4, -1)]
    public void LandingOnTheOrcLaunchesThePlayerUpAndAway(int offset, int direction)
    {
        StandOnOrc(offset);

        Stomp();

        Assert.Equal(expected: -PlayerTuning.StompBounceSpeed, actual: _player.Velocity.Y);
        Assert.Equal(expected: direction * PlayerTuning.MoveSpeed, actual: _player.Velocity.X);
        Assert.Equal(expected: direction, actual: _player.StompBounceDirection);
        Assert.False(_player.Collision.IsGrounded);
    }

    [Theory]
    [InlineData(false, -1)]
    [InlineData(true, 1)]
    public void LandingDeadCentreBouncesBackwards(bool facingLeft, int backwards)
    {
        _player.FacingLeft = facingLeft;
        // The box offset mirrors with the facing, so place it afterwards.
        StandOnOrc(offset: 0);

        Stomp();

        Assert.Equal(expected: backwards, actual: _player.StompBounceDirection);
    }

    [Fact]
    public void LandingAgainBeforeTouchingTheFloorBouncesTheOtherWay()
    {
        _player.StompBounceDirection = -1;
        StandOnOrc(offset: -4);

        Stomp();

        Assert.Equal(expected: 1, actual: _player.StompBounceDirection);
    }

    [Fact]
    public void AStompDeductsOneHitpointAndFlashesWithoutHurtingTheOrc()
    {
        _orc.PainChance = 1;
        StandOnOrc();

        Stomp();

        Assert.Equal(expected: _orc.MaxHealth - PlayerTuning.StompDamage, actual: _orc.Health);
        Assert.Equal(expected: ActorSprite.HurtFlashSteps, actual: _orc.Sprite.HurtFlashStepsLeft);
        Assert.Equal(expected: 0, actual: _orc.PendingKnockbackDirection);
    }

    [Fact]
    public void AFlashingOrcBouncesThePlayerButTakesNothing()
    {
        _orc.Sprite.HurtFlashStepsLeft = 3;
        StandOnOrc();

        Stomp();

        Assert.Equal(expected: -PlayerTuning.StompBounceSpeed, actual: _player.Velocity.Y);
        Assert.Equal(expected: _orc.MaxHealth, actual: _orc.Health);
        Assert.Equal(expected: 3, actual: _orc.Sprite.HurtFlashStepsLeft);
    }

    [Fact]
    public void ADeadOrcIsNotStomped()
    {
        _orc.Health = 0;
        StandOnOrc();

        new StompEnemy(_player, damageEnemy: TestDamage.Unscaled()).Execute(_orc);

        Assert.Equal(expected: 0, actual: _player.StompBounceDirection);
        Assert.Equal(expected: 0, actual: _orc.Health);
    }

    [Fact]
    public void TouchingTheOrcFromTheSideIsNoStomp()
    {
        _player.BoxLeft = _orc.BoxLeft - _player.Width;
        _player.BoxTop = _orc.BoxBottom - _player.Height;

        Stomp();

        AssertNotBounced();
    }

    [Fact]
    public void AHeadTopHeightBesideTheOrcIsNoStomp()
    {
        StandOnOrc();
        _player.BoxLeft = _orc.BoxRight;

        Stomp();

        AssertNotBounced();
    }

    [Fact]
    public void RisingPastTheHeadIsNoStomp()
    {
        StandOnOrc();
        _player.Velocity.Y = -100;

        Stomp();

        Assert.Equal(expected: 0, actual: _player.StompBounceDirection);
        Assert.Equal(expected: _orc.MaxHealth, actual: _orc.Health);
    }
}
