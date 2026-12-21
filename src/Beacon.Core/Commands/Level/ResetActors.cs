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
        roster.Projectiles.Clear();
        foreach (var enemy in roster.All)
        {
            enemy.Revive();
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
