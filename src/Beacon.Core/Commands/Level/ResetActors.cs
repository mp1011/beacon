namespace Beacon.Core.Commands.Level;

/// <summary>
/// Puts the actors back in the state they start a level in: full health, every orc and JawBat alive with no behavior under way, the JawBat
/// flying, and no
/// hit, flash or animation carried over. <see cref="SpawnActors"/> places them.
/// </summary>
[ExceedsDependencyLimit("It resets every actor, and each actor and the player's sprite and vitals are separate models.")]
public sealed class ResetActors(Player player, PlayerVitals vitals, ActorSprite playerSprite, EnemyRoster roster)
{
    public void Execute()
    {
        ResetPlayer();
        foreach (var orc in roster.Orcs)
        {
            ResetOrc(orc);
        }

        foreach (var jawBat in roster.JawBats)
        {
            ResetJawBat(jawBat);
        }
    }

    private void ResetPlayer()
    {
        vitals.Health = vitals.MaxHealth;
        player.FacingLeft = false;
        player.TurnPending = false;
        player.IsCrouching = false;
        player.EnemiesHitBySwing.Clear();
        player.StompBounceDirection = 0;
        Restart(playerSprite, animation: PlayerAnimations.Idle);
    }

    private static void ResetOrc(Orc orc)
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

    private static void ResetJawBat(JawBat jawBat)
    {
        jawBat.Health = jawBat.MaxHealth;
        jawBat.CurrentState = null;
        jawBat.FacingLeft = false;
        jawBat.HasFlapped = false;
        jawBat.PendingKnockbackDirection = 0;
        jawBat.AttackHitRegistered = false;
        jawBat.Collision.IsGrounded = false;
        jawBat.Collision.HitWall = false;
        jawBat.Collision.HitCeiling = false;
        Restart(sprite: jawBat.Sprite, animation: EnemyAnimations.Flying);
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
        sprite.FrameDurationOverride = null;
        sprite.HurtFlashStepsLeft = 0;
    }
}
