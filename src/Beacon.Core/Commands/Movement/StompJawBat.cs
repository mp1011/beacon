namespace Beacon.Core.Commands.Movement;

/// <summary>
/// <see cref="StompEnemy"/> for a JawBat: the same bounce, damage and flash, without putting it into its hurt state.
/// A JawBat passes through the player, so nothing comes to rest on it: a stomp is the falling player's feet crossing
/// the top of its box during the step. A dead JawBat is not stomped.
/// </summary>
public sealed class StompJawBat(Player player, DamageEnemy damageEnemy)
{
    public void Execute(JawBat jawBat)
    {
        if (jawBat.IsDead() || !HasComeDownOn(jawBat))
        {
            return;
        }

        player.BounceOffStomped(jawBat.BoxCentreX);

        if (jawBat.Sprite.HurtFlashStepsLeft == 0)
        {
            damageEnemy.Execute(enemy: jawBat, baseDamage: player.StompDamage);
            jawBat.Sprite.HurtFlashStepsLeft = ActorSprite.HurtFlashSteps;
        }
    }

    private bool HasComeDownOn(JawBat jawBat)
    {
        if (player.Velocity.Y <= 0 || player.BoxLeft >= jawBat.BoxRight || jawBat.BoxLeft >= player.BoxRight)
        {
            return false;
        }

        // How far the feet and the top closed on each other this step, rounded up for the subpixels.
        var closed = (player.Velocity.Y - jawBat.Velocity.Y) / IMovable.SubpixelsPerPixel + 1;
        var depth = player.BoxBottom - jawBat.BoxTop;
        return depth > 0 && depth <= closed;
    }
}
