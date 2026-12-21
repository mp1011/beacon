namespace Beacon.Core.Behaviors;

/// <summary>
/// One shot, standing still and facing the player. It plays <c>attack</c> with its bite hitbox switched off, holds on the
/// frame before the open jaw for <see cref="Scittertooth.FireballWindupSteps"/> steps, and releases the fireball on the open-jaw
/// frame (the first with a damage hitbox; the last frame if none has one). A shot played to its end starts the fireball
/// cooldown; one cut short (a hit on the weak spot) neither shoots, if it was still winding up, nor starts it.
/// </summary>
public sealed class FireballBehavior(SensePlayer sensePlayer, ShootFireball shootFireball) : IBehaviorState<Scittertooth>
{
    public void OnStateEnter(Scittertooth enemy)
    {
        var offset = sensePlayer.Execute(enemy).Offset;
        if (offset != 0)
        {
            enemy.FacingLeft = offset < 0;
        }

        enemy.Walk(0);

        // The bite's damage hitboxes are on these frames: a shot is not a bite, so it counts as one already landed.
        enemy.AttackHitRegistered = true;
        enemy.FireballReleased = false;
        enemy.Play(EnemyAnimations.Attack, loops: false);

        var release = ReleaseFrame(enemy);
        if (release > 0 && enemy.FireballWindupSteps > 0)
        {
            enemy.Sprite.HoldFrame = release - 1;
            enemy.FireballWindupStepsLeft = enemy.FireballWindupSteps;
        }
        else
        {
            enemy.FireballWindupStepsLeft = 0;
        }
    }

    public void OnStateUpdate(Scittertooth enemy)
    {
        enemy.Walk(0);

        // A hit this step is about to interrupt the shot.
        if (enemy.FireballReleased || enemy.PendingKnockbackDirection != 0)
        {
            return;
        }

        var sprite = enemy.Sprite;
        if (sprite.HoldFrame is { } hold && sprite.Frame >= hold)
        {
            if (enemy.FireballWindupStepsLeft > 0)
            {
                enemy.FireballWindupStepsLeft--;
            }

            if (enemy.FireballWindupStepsLeft == 0)
            {
                sprite.HoldFrame = null;
            }
        }

        if (sprite.Frame >= ReleaseFrame(enemy))
        {
            enemy.FireballReleased = true;
            shootFireball.Execute(enemy);
        }
    }

    public void OnStateExit(Scittertooth enemy)
    {
        enemy.Sprite.HoldFrame = null;
        if (enemy.Sprite.Finished)
        {
            enemy.AttackCooldownStepsLeft = enemy.FireballCooldownSteps;
        }
    }

    /// <summary>The index of the open-jaw frame of <c>attack</c>.</summary>
    private static int ReleaseFrame(Scittertooth enemy)
    {
        var frames = enemy.Sprite.FramesOf(EnemyAnimations.Attack);
        var open = frames.ToList().FindIndex(frame => frame.DamageHitbox is not null);
        return open >= 0 ? open : Math.Max(frames.Count - 1, 0);
    }
}
