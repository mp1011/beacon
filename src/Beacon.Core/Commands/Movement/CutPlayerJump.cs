namespace Beacon.Core.Commands.Movement;

/// <summary>Shortens the player's jump once the jump key is up, by capping how fast they are still rising. A stomp bounce is not cut.</summary>
public sealed class CutPlayerJump(Player player, InputState input)
{
    public void Execute()
    {
        if (!input.JumpHeld && player.StompBounceDirection == 0)
        {
            // Up is negative.
            player.Velocity.Y = Math.Max(player.Velocity.Y, -Player.ReleasedJumpSpeed);
        }
    }
}
