namespace Beacon.Core.Tests.Commands.Animation;

public class SelectPlayerAnimationTests
{
    private readonly Player _player = new();
    private readonly ActorSprite _sprite = new() { Animation = PlayerAnimations.Idle };
    private readonly InputState _input = new();

    public SelectPlayerAnimationTests() => _player.Collision.IsGrounded = true;

    private void Select() => new SelectPlayerAnimation(_player, _sprite, _input).Execute();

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
    public void AFallingPlayerShowsFrameThreeOfJump()
    {
        _player.Collision.IsGrounded = false;
        _player.Velocity.Y = 500;

        Select();

        Assert.Equal((PlayerAnimations.Jump, 2, 2), (_sprite.Animation, _sprite.Frame, _sprite.HoldFrame));
    }

    [Fact]
    public void ARisingPlayerPlaysJumpFromItsFirstFrame()
    {
        _player.Collision.IsGrounded = false;
        _player.Velocity.Y = -500;

        Select();

        Assert.Equal((PlayerAnimations.Jump, 0, 2), (_sprite.Animation, _sprite.Frame, _sprite.HoldFrame));
    }

    [Fact]
    public void TheAirborneJumpIsNotRestartedEachStep()
    {
        _player.Collision.IsGrounded = false;
        _player.Velocity.Y = -500;
        Select();
        _sprite.Frame = 1;
        _sprite.StepsOnFrame = 4;
        _player.Velocity.Y = 100;

        Select();

        Assert.Equal((1, 4), (_sprite.Frame, _sprite.StepsOnFrame));
    }

    [Fact]
    public void LandingShowsTheLastJumpFrameOnce()
    {
        _player.Collision.IsGrounded = false;
        Select();

        _player.Collision.IsGrounded = true;
        Select();

        Assert.Equal((PlayerAnimations.Jump, 3, false, null), (_sprite.Animation, _sprite.Frame, _sprite.Loops, _sprite.HoldFrame));

        Select();
        Assert.Equal(PlayerAnimations.Jump, _sprite.Animation);

        _sprite.Finished = true;
        Select();
        Assert.Equal(PlayerAnimations.Idle, _sprite.Animation);
    }

    [Fact]
    public void WalkingOnInterruptsTheLanding()
    {
        _player.Collision.IsGrounded = false;
        Select();
        _player.Collision.IsGrounded = true;
        Select();
        _player.Velocity.X = Player.MoveSpeed;

        Select();

        Assert.Equal(PlayerAnimations.Walk, _sprite.Animation);
    }

    [Fact]
    public void TheAttackKeyPlaysAttackOnce()
    {
        _input.AttackPressed = true;

        Select();

        Assert.Equal((PlayerAnimations.Attack, false, false), (_sprite.Animation, _sprite.Loops, _input.AttackPressed));

        _player.Velocity.X = Player.MoveSpeed;
        Select();
        Assert.Equal(PlayerAnimations.Attack, _sprite.Animation);

        _sprite.Finished = true;
        Select();
        Assert.Equal(PlayerAnimations.Walk, _sprite.Animation);
    }

    [Fact]
    public void AnAttackPressDuringAnAttackDoesNotRestartIt()
    {
        _input.AttackPressed = true;
        Select();
        _sprite.Frame = 2;
        _input.AttackPressed = true;

        Select();

        Assert.Equal((2, false), (_sprite.Frame, _input.AttackPressed));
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
