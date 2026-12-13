namespace Beacon.Core.Commands.Level;

/// <summary>
/// Puts the actors back in the state they start a level in: full health, the orc alive with no behavior under way, and no
/// hit, flash or animation carried over. <see cref="SpawnActors"/> places them.
/// </summary>
public sealed class ResetActors(Player player, PlayerVitals vitals, ActorSprite playerSprite, Orc orc)
{
    public void Execute()
    {
        ResetPlayer();
        ResetOrc();
    }

    private void ResetPlayer()
    {
        vitals.Health = vitals.MaxHealth;
        player.FacingLeft = false;
        player.TurnPending = false;
        player.IsCrouching = false;
        player.AttackHitRegistered = false;
        player.StompBounceDirection = 0;
        Restart(playerSprite, animation: PlayerAnimations.Idle);
    }

    private void ResetOrc()
    {
        orc.Health = orc.MaxHealth;
        orc.CurrentState = null;
        orc.FacingLeft = false;
        orc.PendingKnockbackDirection = 0;
        orc.KnockbackStepsLeft = 0;
        orc.AttackCooldownStepsLeft = 0;
        orc.AttackHitRegistered = false;
        Restart(sprite: orc.Sprite, animation: EnemyAnimations.Idle);
    }

    private static void Restart(ActorSprite sprite, string animation)
    {
        sprite.Animation = animation;
        sprite.Frame = 0;
        sprite.StepsOnFrame = 0;
        sprite.Loops = true;
        sprite.HoldFrame = null;
        sprite.Finished = false;
        sprite.MirrorOverride = null;
        sprite.HurtFlashStepsLeft = 0;
    }
}
