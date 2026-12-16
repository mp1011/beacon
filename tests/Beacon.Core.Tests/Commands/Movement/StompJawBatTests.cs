namespace Beacon.Core.Tests.Commands.Movement;

public class StompJawBatTests
{
    private readonly Player _player = new();
    private readonly JawBat _jawBat = new() { Position = { X = 100, Y = 100 } };

    public StompJawBatTests() => FallOntoTheBat();

    /// <summary>The player's feet have just passed the top of the bat's box, their centre this far right of its.</summary>
    private void FallOntoTheBat(int offset = 4)
    {
        _player.BoxLeft = _jawBat.BoxCentreX - _player.Width / 2 + offset;
        _player.BoxTop = _jawBat.BoxTop - _player.Height + 1;
        _player.Velocity.Y = 2 * IMovable.SubpixelsPerPixel;
    }

    private void Stomp() => new StompJawBat(_player, damageEnemy: TestDamage.Unscaled()).Execute(_jawBat);

    private void AssertNotStomped(int health)
    {
        Assert.Equal(expected: 0, actual: _player.StompBounceDirection);
        Assert.Equal(expected: health, actual: _jawBat.Health);
    }

    [Theory]
    [InlineData(4, 1)]
    [InlineData(-4, -1)]
    public void FallingOntoTheBatBouncesThePlayerUpAndAway(int offset, int direction)
    {
        FallOntoTheBat(offset);

        Stomp();

        Assert.Equal(expected: -PlayerTuning.StompBounceSpeed, actual: _player.Velocity.Y);
        Assert.Equal(expected: direction * PlayerTuning.MoveSpeed, actual: _player.Velocity.X);
        Assert.Equal(expected: direction, actual: _player.StompBounceDirection);
    }

    [Fact]
    public void AStompDamagesAndFlashesTheBatWithoutHurtingIt()
    {
        Stomp();

        Assert.Equal(expected: _jawBat.MaxHealth - PlayerTuning.StompDamage, actual: _jawBat.Health);
        Assert.Equal(expected: ActorSprite.HurtFlashSteps, actual: _jawBat.Sprite.HurtFlashStepsLeft);
        Assert.Equal(expected: 0, actual: _jawBat.PendingKnockbackDirection);
    }

    [Fact]
    public void AFlashingBatBouncesThePlayerButTakesNothing()
    {
        _jawBat.Sprite.HurtFlashStepsLeft = 1;

        Stomp();

        Assert.Equal(expected: -PlayerTuning.StompBounceSpeed, actual: _player.Velocity.Y);
        Assert.Equal(expected: _jawBat.MaxHealth, actual: _jawBat.Health);
    }

    [Fact]
    public void ADeadBatIsNotStomped()
    {
        _jawBat.Health = 0;

        Stomp();

        AssertNotStomped(health: 0);
    }

    [Fact]
    public void ARisingPlayerDoesNotStomp()
    {
        _player.Velocity.Y = -IMovable.SubpixelsPerPixel;

        Stomp();

        AssertNotStomped(_jawBat.MaxHealth);
    }

    [Fact]
    public void RunningIntoTheBatsSideDoesNotStomp()
    {
        _player.BoxTop = _jawBat.BoxBottom - _player.Height;

        Stomp();

        AssertNotStomped(_jawBat.MaxHealth);
    }

    [Fact]
    public void FallingPastTheBatDoesNotStomp()
    {
        _player.BoxLeft = _jawBat.BoxRight;

        Stomp();

        AssertNotStomped(_jawBat.MaxHealth);
    }
}
