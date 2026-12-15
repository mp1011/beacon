namespace Beacon.Core.Commands.Movement;

/// <summary>
/// <see cref="StompEnemy"/> for the JawBat: the same bounce, damage and flash, without putting it into its hurt state.
/// The JawBat passes through the player, so nothing comes to rest on it: a stomp is the falling player's feet crossing
/// the top of its box during the step. A dead JawBat is not stomped.
/// </summary>
public sealed class StompJawBat(Player player, JawBat jawBat)
{
    public void Execute()
    {
        if (jawBat.IsDead() || !HasComeDownOnIt())
        {
            return;
        }

        player.StompBounceDirection = BounceDirection();
        player.Velocity.X = player.StompBounceDirection * Player.MoveSpeed;
        player.Velocity.Y = -Player.StompBounceSpeed;
        player.Collision.IsGrounded = false;
        player.CoyoteStepsLeft = 0;

        if (jawBat.Sprite.HurtFlashStepsLeft == 0)
        {
            jawBat.ChangeHealth(-Player.StompDamage);
            jawBat.Sprite.HurtFlashStepsLeft = ActorSprite.HurtFlashSteps;
        }
    }

    private bool HasComeDownOnIt()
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

    private int BounceDirection()
    {
        if (player.StompBounceDirection != 0)
        {
            return -player.StompBounceDirection;
        }

        var away = Math.Sign(player.BoxCentreX - jawBat.BoxCentreX);
        if (away != 0)
        {
            return away;
        }

        return player.FacingLeft ? 1 : -1;
    }
}
