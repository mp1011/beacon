namespace Beacon.Core.Commands.Movement;

/// <summary>
/// Bounces a player who has come down on the orc: up, and away from its centre (backwards if dead centre), until they
/// land. Coming down on it again before then bounces them the other way, so a wall cannot keep them there. A stomp
/// deducts <see cref="Player.StompDamage"/> and starts the hurt flash, but never puts the orc into its hurt state; a
/// flashing orc takes nothing. A dead orc is not stomped.
/// </summary>
public sealed class StompEnemy(Player player, Orc orc)
{
    public void Execute()
    {
        if (orc.IsDead() || !IsOnTheOrc())
        {
            return;
        }

        player.StompBounceDirection = BounceDirection();
        player.Velocity.X = player.StompBounceDirection * Player.MoveSpeed;
        player.Velocity.Y = -Player.StompBounceSpeed;
        player.Collision.IsGrounded = false;
        player.CoyoteStepsLeft = 0;

        if (orc.Sprite.HurtFlashStepsLeft == 0)
        {
            orc.ChangeHealth(-Player.StompDamage);
            orc.Sprite.HurtFlashStepsLeft = ActorSprite.HurtFlashSteps;
        }
    }

    // Separating the bodies leaves a player who came down on the orc resting exactly on its head.
    private bool IsOnTheOrc() =>
        player.Velocity.Y >= 0 && player.BoxBottom == orc.BoxTop
        && player.BoxLeft < orc.BoxRight && orc.BoxLeft < player.BoxRight;

    private int BounceDirection()
    {
        if (player.StompBounceDirection != 0)
        {
            return -player.StompBounceDirection;
        }

        var away = Math.Sign(player.BoxCentreX - orc.BoxCentreX);
        if (away != 0)
        {
            return away;
        }

        return player.FacingLeft ? 1 : -1;
    }
}
