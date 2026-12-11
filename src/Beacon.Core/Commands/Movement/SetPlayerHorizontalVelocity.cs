namespace Beacon.Core.Commands.Movement;

/// <summary>
/// Moves the player's horizontal velocity one fixed step toward what the held keys ask for: speeding up by
/// <see cref="Player.Acceleration"/>, or by <see cref="Player.Deceleration"/> stopping first when no direction is held
/// or the held one is against the current motion. A crouching player stops at once.
/// </summary>
public sealed class SetPlayerHorizontalVelocity(Player player, InputState input)
{
    public void Execute()
    {
        if (player.IsCrouching)
        {
            player.Velocity.X = 0;
            return;
        }

        var direction = input.WalkDirection;
        var velocity = player.Velocity.X;
        var braking = velocity != 0 && Math.Sign(velocity) != direction;
        var target = braking ? 0 : direction * Player.MoveSpeed;
        var change = braking ? Player.Deceleration : Player.Acceleration;
        player.Velocity.X = velocity + Math.Clamp(value: target - velocity, min: -change, max: change);
    }
}
