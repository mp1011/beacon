namespace Beacon.Core.Commands.Animation;

/// <summary>
/// <see cref="HurtPlayerWithOrcAttack"/> for a Scittertooth: when the shown frame of its bite has a damage hitbox touching
/// the player's main hitbox, the player plays the Hurt animation from the start and loses <see cref="Scittertooth.BiteDamage"/>.
/// A bite hurts once (see <see cref="Scittertooth.AttackHitRegistered"/>). Bodies touching with no bite do nothing. One
/// just hit on its weak spot (its bite is interrupted), or dead, does not land its bite. A player still flashing from an
/// earlier hit cannot be hit.
/// </summary>
public sealed class HurtPlayerWithScittertoothBite(
    Player player,
    ActorSprite playerSprite,
    PlaceFrameHitbox placeFrameHitbox,
    PlayerVitals vitals)
{
    public void Execute(Scittertooth scittertooth)
    {
        if (scittertooth.IsDead() || playerSprite.HurtFlashStepsLeft > 0)
        {
            return;
        }

        var sprite = scittertooth.Sprite;
        if (scittertooth.PendingKnockbackDirection != 0
            || scittertooth.AttackHitRegistered
            || sprite.Animation != EnemyAnimations.Attack
            || sprite.Finished)
        {
            return;
        }

        var frames = sprite.Frames;
        if (sprite.Frame >= frames.Count
            || placeFrameHitbox.Execute(
                body: scittertooth,
                frames[sprite.Frame],
                hitbox: frames[sprite.Frame].DamageHitbox,
                mirrored: scittertooth.FacingLeft
            ) is not { } bite
            || !Overlaps(bite))
        {
            return;
        }

        scittertooth.AttackHitRegistered = true;
        vitals.ChangeHealth(-scittertooth.BiteDamage);
        playerSprite.StartHurt();
    }

    private bool Overlaps(PixelRect box) =>
        box.X < player.BoxRight && player.BoxLeft < box.X + box.Width
        && box.Y < player.BoxBottom && player.BoxTop < box.Y + box.Height;
}
