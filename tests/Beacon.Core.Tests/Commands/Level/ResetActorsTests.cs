namespace Beacon.Core.Tests.Commands.Level;

public class ResetActorsTests
{
    private readonly Player _player = new() { FacingLeft = true, TurnPending = true, IsCrouching = true, AttackHitRegistered = true, StompBounceDirection = 1 };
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
        CurrentState = new EnemyBehaviorState(new DeathBehavior()),
    };

    private void Reset()
    {
        _orc.Sprite.Animation = EnemyAnimations.Dead;
        _orc.Sprite.Frame = 2;
        _orc.Sprite.Loops = false;
        _orc.Sprite.Finished = true;
        _orc.Sprite.HurtFlashStepsLeft = 4;
        new ResetActors(_player, _vitals, playerSprite: _sprite, _orc).Execute();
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
                _player.AttackHitRegistered,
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
