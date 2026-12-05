namespace Beacon.Core.Commands.Movement;

/// <summary>Shortens the player's jump once the jump key is up, by capping how fast they are still rising.</summary>
public sealed class CutPlayerJump(Player player, InputState input)
{
    public void Execute()
    {
        if (!input.JumpHeld)
        {
            // Up is negative.
            player.Velocity.Y = Math.Max(player.Velocity.Y, -Player.ReleasedJumpSpeed);
        }
    }
}
