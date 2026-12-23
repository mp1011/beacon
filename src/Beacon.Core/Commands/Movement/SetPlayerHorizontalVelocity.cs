namespace Beacon.Core.Commands.Movement;

/// <summary>
/// Moves the player's horizontal velocity one fixed step toward what the held keys ask for: speeding up by
/// <see cref="Player.Acceleration"/>, or by <see cref="Player.Deceleration"/> stopping first when no direction is held
/// or the held one is against the current motion. A crouching player stops at once. While an attack that
/// started on the ground plays, no direction counts as held, so the player brakes, unless they jump out of it. A stomp bounce carries the player at
/// full speed whatever is held, until they land.
/// </summary>
public sealed class SetPlayerHorizontalVelocity(Player player, InputState input)
{
    public void Execute()
    {
        if (player.Collision.IsGrounded)
        {
            player.StompBounceDirection = 0;
        }

        if (player.StompBounceDirection != 0)
        {
            player.Velocity.X = player.StompBounceDirection * player.MoveSpeed;
            return;
        }

        if (player.IsCrouching)
        {
            player.Velocity.X = 0;
            return;
        }

        var direction = IsSwingingOnTheGround() ? 0 : input.WalkDirection;
        var velocity = player.Velocity.X;
        var braking = velocity != 0 && Math.Sign(velocity) != direction;
        var target = braking ? 0 : direction * player.MoveSpeed;
        var change = braking ? player.Deceleration : player.Acceleration;
        player.Velocity.X = velocity + Math.Clamp(value: target - velocity, min: -change, max: change);
    }

    private bool IsSwingingOnTheGround() =>
        player.AttackedFromGround
        && player.Collision.IsGrounded
        && player.Sprite.Animation is PlayerAnimations.Attack or PlayerAnimations.CrouchAttack
        && !player.Sprite.Finished;
}
