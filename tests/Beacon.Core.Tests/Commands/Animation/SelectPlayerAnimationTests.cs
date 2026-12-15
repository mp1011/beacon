namespace Beacon.Core.Tests.Commands.Animation;

public class SelectPlayerAnimationTests
{
    private readonly Player _player = new();
    private readonly ActorSprite _sprite = new() { Animation = PlayerAnimations.Idle };
    private readonly InputState _input = new();

    public SelectPlayerAnimationTests() => _player.Collision.IsGrounded = true;

    private void Select() => new SelectPlayerAnimation(_player, _sprite, _input).Execute();

    [Theory]
    [InlineData(-PlayerTuning.MoveSpeed)]
    [InlineData(PlayerTuning.MoveSpeed)]
    public void AMovingPlayerWalks(int velocity)
    {
        _player.FacingLeft = velocity < 0;
        _player.Velocity.X = velocity;

        Select();

        Assert.Equal(expected: PlayerAnimations.Walk, actual: _sprite.Animation);
    }

    [Fact]
    public void AStillPlayerIdles()
    {
        _sprite.Animation = PlayerAnimations.Walk;

        Select();

        Assert.Equal(expected: PlayerAnimations.Idle, actual: _sprite.Animation);
    }

    [Fact]
    public void AFallingPlayerShowsFrameThreeOfJump()
    {
        _player.Collision.IsGrounded = false;
        _player.Velocity.Y = 500;

        Select();

        Assert.Equal(
            expected: (PlayerAnimations.Jump, 2, 2),
            actual: (_sprite.Animation, _sprite.Frame, _sprite.HoldFrame)
        );
    }

    [Fact]
    public void ARisingPlayerPlaysJumpFromItsFirstFrame()
    {
        _player.Collision.IsGrounded = false;
        _player.Velocity.Y = -500;

        Select();

        Assert.Equal(
            expected: (PlayerAnimations.Jump, 0, 2),
            actual: (_sprite.Animation, _sprite.Frame, _sprite.HoldFrame)
        );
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

        Assert.Equal(expected: (1, 4), actual: (_sprite.Frame, _sprite.StepsOnFrame));
    }

    [Fact]
    public void LandingShowsTheLastJumpFrameOnce()
    {
        _player.Collision.IsGrounded = false;
        Select();

        _player.Collision.IsGrounded = true;
        Select();

        Assert.Equal(
            expected: (PlayerAnimations.Jump, 3, false, null),
            actual: (_sprite.Animation, _sprite.Frame, _sprite.Loops, _sprite.HoldFrame)
        );

        Select();
        Assert.Equal(expected: PlayerAnimations.Jump, actual: _sprite.Animation);

        _sprite.Finished = true;
        Select();
        Assert.Equal(expected: PlayerAnimations.Idle, actual: _sprite.Animation);
    }

    [Fact]
    public void WalkingOnInterruptsTheLanding()
    {
        _player.Collision.IsGrounded = false;
        Select();
        _player.Collision.IsGrounded = true;
        Select();
        _player.Velocity.X = PlayerTuning.MoveSpeed;

        Select();

        Assert.Equal(expected: PlayerAnimations.Walk, actual: _sprite.Animation);
    }

    [Fact]
    public void TheAttackKeyPlaysAttackOnce()
    {
        _input.AttackPressed = true;

        Select();

        Assert.Equal(
            expected: (PlayerAnimations.Attack, false, false),
            actual: (_sprite.Animation, _sprite.Loops, _input.AttackPressed)
        );

        _player.Velocity.X = PlayerTuning.MoveSpeed;
        Select();
        Assert.Equal(expected: PlayerAnimations.Attack, actual: _sprite.Animation);

        _sprite.Finished = true;
        Select();
        Assert.Equal(expected: PlayerAnimations.Walk, actual: _sprite.Animation);
    }

    [Fact]
    public void AnAttackPressDuringAnAttackDoesNotRestartIt()
    {
        _input.AttackPressed = true;
        Select();
        _sprite.Frame = 2;
        _input.AttackPressed = true;

        Select();

        Assert.Equal(expected: (2, false), actual: (_sprite.Frame, _input.AttackPressed));
    }

    [Fact]
    public void ACrouchingPlayerPlaysCrouchAndHoldsItsThirdFrame()
    {
        _player.IsCrouching = true;

        Select();

        Assert.Equal(
            expected: (PlayerAnimations.Crouch, 0, 2),
            actual: (_sprite.Animation, _sprite.Frame, _sprite.HoldFrame)
        );

        _sprite.Frame = 2;
        Select();
        Assert.Equal(expected: (PlayerAnimations.Crouch, 2), actual: (_sprite.Animation, _sprite.Frame));
    }

    [Fact]
    public void StandingUpShowsTheLastCrouchFrameOnce()
    {
        _player.IsCrouching = true;
        Select();

        _player.IsCrouching = false;
        Select();

        Assert.Equal(
            expected: (PlayerAnimations.Crouch, 3, null),
            actual: (_sprite.Animation, _sprite.Frame, _sprite.HoldFrame)
        );

        Select();
        Assert.Equal(expected: PlayerAnimations.Crouch, actual: _sprite.Animation);

        _sprite.Finished = true;
        Select();
        Assert.Equal(expected: PlayerAnimations.Idle, actual: _sprite.Animation);
    }

    [Fact]
    public void AttackingWhileCrouchedPlaysCrouchAttackThenReturnsToTheHeldCrouch()
    {
        _player.IsCrouching = true;
        Select();
        _input.AttackPressed = true;

        Select();

        Assert.Equal(
            expected: (PlayerAnimations.CrouchAttack, 0, false),
            actual: (_sprite.Animation, _sprite.Frame, _sprite.Loops)
        );

        _sprite.Frame = 2;
        _input.AttackPressed = true;
        Select();
        Assert.Equal(expected: (PlayerAnimations.CrouchAttack, 2), actual: (_sprite.Animation, _sprite.Frame));

        _sprite.Finished = true;
        Select();
        Assert.Equal(
            expected: (PlayerAnimations.Crouch, 2, 2),
            actual: (_sprite.Animation, _sprite.Frame, _sprite.HoldFrame)
        );
    }

    [Fact]
    public void ACrouchAttackPlaysOutAfterStandingUp()
    {
        _player.IsCrouching = true;
        _input.AttackPressed = true;
        Select();
        _player.IsCrouching = false;

        Select();

        Assert.Equal(expected: PlayerAnimations.CrouchAttack, actual: _sprite.Animation);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void AChangeOfFacingPlaysTurnOnceMirroredByTheOldFacing(bool facingLeft)
    {
        Turn(facingLeft);

        Assert.Equal(
            expected: (PlayerAnimations.Turn, 0, false, (bool?)!facingLeft),
            actual: (_sprite.Animation, _sprite.Frame, _sprite.Loops, _sprite.MirrorOverride)
        );
    }

    [Fact]
    public void TurnPlaysOutThenWalkTakesOver()
    {
        Turn(facingLeft: true);
        _sprite.Frame = 1;
        _player.Velocity.X = -PlayerTuning.MoveSpeed;

        Select();

        Assert.Equal(expected: (PlayerAnimations.Turn, 1), actual: (_sprite.Animation, _sprite.Frame));

        _sprite.Finished = true;
        Select();
        Assert.Equal(
            expected: (PlayerAnimations.Walk, (bool?)null),
            actual: (_sprite.Animation, _sprite.MirrorOverride)
        );
    }

    [Fact]
    public void ReversingAgainDuringATurnStartsTheOppositeTurn()
    {
        Turn(facingLeft: true);
        _sprite.Frame = 2;

        Turn(facingLeft: false);

        Assert.Equal(
            expected: (PlayerAnimations.Turn, 0, (bool?)true),
            actual: (_sprite.Animation, _sprite.Frame, _sprite.MirrorOverride)
        );
    }

    [Fact]
    public void LeavingTheGroundOrAttackingEndsATurn()
    {
        Turn(facingLeft: true);
        _player.Collision.IsGrounded = false;
        Select();
        Assert.Equal(
            expected: (PlayerAnimations.Jump, (bool?)null),
            actual: (_sprite.Animation, _sprite.MirrorOverride)
        );

        _player.Collision.IsGrounded = true;
        Turn(facingLeft: true);
        _input.AttackPressed = true;
        Select();
        Assert.Equal(
            expected: (PlayerAnimations.Attack, (bool?)null),
            actual: (_sprite.Animation, _sprite.MirrorOverride)
        );
    }

    private void Turn(bool facingLeft)
    {
        _player.FacingLeft = facingLeft;
        _player.TurnPending = true;
        Select();
    }

    [Fact]
    public void ANewAnimationStartsOnItsFirstFrame()
    {
        _sprite.Frame = 2;
        _sprite.StepsOnFrame = 7;
        _player.Velocity.X = PlayerTuning.MoveSpeed;

        Select();

        Assert.Equal(expected: (0, 0), actual: (_sprite.Frame, _sprite.StepsOnFrame));
    }

    [Fact]
    public void AnUnchangedAnimationKeepsItsPlace()
    {
        _sprite.Frame = 2;
        _sprite.StepsOnFrame = 7;

        Select();

        Assert.Equal(expected: (2, 7), actual: (_sprite.Frame, _sprite.StepsOnFrame));
    }
}
