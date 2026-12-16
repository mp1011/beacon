namespace Beacon.Core.Tests.Commands.Level;

public class ResetActorsTests
{
    private readonly Player _player = new() { FacingLeft = true, TurnPending = true, IsCrouching = true, StompBounceDirection = 1 };
    private readonly PlayerVitals _vitals = new() { Health = 0, MaxHealth = 40, LightCharges = 5 };
    private readonly ActorSprite _sprite = new()
    {
        Animation = PlayerAnimations.Hurt,
        Frame = 2,
        StepsOnFrame = 3,
        Loops = false,
        HoldFrame = 2,
        Finished = true,
        MirrorOverride = true,
        HurtFlashStepsLeft = 4,
    };
    private readonly Orc _orc = new()
    {
        Health = 0,
        FacingLeft = true,
        PendingKnockbackDirection = 1,
        KnockbackStepsLeft = 3,
        AttackCooldownStepsLeft = 4,
        AttackHitRegistered = true,
        CurrentState = new EnemyBehaviorState<Orc>(new DeathBehavior()),
    };

    private readonly JawBat _jawBat = new()
    {
        Health = 0,
        FacingLeft = true,
        HasFlapped = true,
        Collision = { IsGrounded = true, HitWall = true, HitCeiling = true },
        CurrentState = new EnemyBehaviorState<JawBat>(new HoverBehavior(new FlapWings())),
        PendingKnockbackDirection = 1,
        AttackHitRegistered = true,
    };

    private void Reset()
    {
        _orc.Sprite.Animation = EnemyAnimations.Dead;
        _orc.Sprite.Frame = 2;
        _orc.Sprite.Loops = false;
        _orc.Sprite.Finished = true;
        _orc.Sprite.HurtFlashStepsLeft = 4;
        _jawBat.Sprite.Animation = EnemyAnimations.Hurt;
        _jawBat.Sprite.Frame = 2;
        _jawBat.Sprite.Loops = false;
        _jawBat.Sprite.Finished = true;
        _jawBat.Sprite.HurtFlashStepsLeft = 4;
        _jawBat.Sprite.FrameDurationOverride = 2;
        _player.EnemiesHitBySwing.Add(_orc);
        var roster = TestRosters.Of(_orc);
        roster.JawBats.Add(_jawBat);
        new ResetActors(_player, _vitals, playerSprite: _sprite, roster).Execute();
    }

    [Fact]
    public void RestoresThePlayersHealthAndKeepsTheirLightCharges()
    {
        Reset();

        Assert.Equal(expected: (40, 5), actual: (_vitals.Health, _vitals.LightCharges));
    }

    [Fact]
    public void ForgetsWhatThePlayerWasDoing()
    {
        Reset();

        Assert.Equal(
            expected: (false, false, false, false, 0),
            actual: (
                _player.FacingLeft,
                _player.TurnPending,
                _player.IsCrouching,
                _player.EnemiesHitBySwing.Count > 0,
                _player.StompBounceDirection
            )
        );
        Assert.Equal(
            expected: (PlayerAnimations.Idle, 0, 0, true, false, 0),
            actual: (
                _sprite.Animation,
                _sprite.Frame,
                _sprite.StepsOnFrame,
                _sprite.Loops,
                _sprite.Finished,
                _sprite.HurtFlashStepsLeft
            )
        );
        Assert.Null(_sprite.HoldFrame);
        Assert.Null(_sprite.MirrorOverride);
    }

    [Fact]
    public void PutsTheJawBatBackToFlyingAsItStarted()
    {
        Reset();

        Assert.False(_jawBat.FacingLeft);
        Assert.False(_jawBat.HasFlapped);
        Assert.False(_jawBat.Collision.IsGrounded);
        Assert.False(_jawBat.Collision.HitWall);
        Assert.False(_jawBat.Collision.HitCeiling);
        Assert.Null(_jawBat.CurrentState);
        Assert.Equal(expected: 0, actual: _jawBat.PendingKnockbackDirection);
        Assert.False(_jawBat.AttackHitRegistered);
        Assert.Null(_jawBat.Sprite.FrameDurationOverride);
        Assert.Equal(expected: _jawBat.MaxHealth, actual: _jawBat.Health);
        Assert.Equal(
            expected: (EnemyAnimations.Flying, 0, true, false, 0),
            actual: (
                _jawBat.Sprite.Animation,
                _jawBat.Sprite.Frame,
                _jawBat.Sprite.Loops,
                _jawBat.Sprite.Finished,
                _jawBat.Sprite.HurtFlashStepsLeft
            )
        );
    }

    [Fact]
    public void RevivesTheOrcWithNothingUnderWay()
    {
        Reset();

        Assert.Equal(expected: _orc.MaxHealth, actual: _orc.Health);
        Assert.Null(_orc.CurrentState);
        Assert.Equal(
            expected: (false, 0, 0, 0, false),
            actual: (
                _orc.FacingLeft,
                _orc.PendingKnockbackDirection,
                _orc.KnockbackStepsLeft,
                _orc.AttackCooldownStepsLeft,
                _orc.AttackHitRegistered
            )
        );
        Assert.Equal(
            expected: (EnemyAnimations.Idle, 0, true, false, 0),
            actual: (
                _orc.Sprite.Animation,
                _orc.Sprite.Frame,
                _orc.Sprite.Loops,
                _orc.Sprite.Finished,
                _orc.Sprite.HurtFlashStepsLeft
            )
        );
    }
}
