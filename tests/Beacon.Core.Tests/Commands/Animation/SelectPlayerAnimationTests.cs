namespace Beacon.Core.Tests.Commands.Animation;

public class SelectPlayerAnimationTests
{
    private readonly Player _player = new();
    private readonly ActorSprite _sprite = new() { Animation = PlayerAnimations.Idle };

    private void Select() => new SelectPlayerAnimation(_player, _sprite).Execute();

    [Theory]
    [InlineData(-Player.MoveSpeed)]
    [InlineData(Player.MoveSpeed)]
    public void AMovingPlayerWalks(int velocity)
    {
        _player.Velocity.X = velocity;

        Select();

        Assert.Equal(PlayerAnimations.Walk, _sprite.Animation);
    }

    [Fact]
    public void AStillPlayerIdles()
    {
        _sprite.Animation = PlayerAnimations.Walk;

        Select();

        Assert.Equal(PlayerAnimations.Idle, _sprite.Animation);
    }

    [Fact]
    public void APlayerOnlyFallingIdles()
    {
        _sprite.Animation = PlayerAnimations.Walk;
        _player.Velocity.Y = 500;

        Select();

        Assert.Equal(PlayerAnimations.Idle, _sprite.Animation);
    }

    [Fact]
    public void ANewAnimationStartsOnItsFirstFrame()
    {
        _sprite.Frame = 2;
        _sprite.StepsOnFrame = 7;
        _player.Velocity.X = Player.MoveSpeed;

        Select();

        Assert.Equal((0, 0), (_sprite.Frame, _sprite.StepsOnFrame));
    }

    [Fact]
    public void AnUnchangedAnimationKeepsItsPlace()
    {
        _sprite.Frame = 2;
        _sprite.StepsOnFrame = 7;

        Select();

        Assert.Equal((2, 7), (_sprite.Frame, _sprite.StepsOnFrame));
    }
}
