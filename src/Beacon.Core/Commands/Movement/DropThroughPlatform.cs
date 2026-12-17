namespace Beacon.Core.Commands.Movement;

/// <summary>A jump press while crouching on a platform drops the player through it instead.</summary>
public sealed class DropThroughPlatform(Player player, InputState input)
{
    public void Execute()
    {
        if (!input.JumpPressed || !player.IsCrouching || !player.Collision.OnPlatform)
        {
            return;
        }

        // A platform only holds a body whose bottom is at or above its top, so one pixel down is through it.
        player.Position.Y++;
        player.Collision.IsGrounded = false;
        player.Collision.OnPlatform = false;
        input.JumpPressed = false;
        player.JumpBufferStepsLeft = 0;
        // A further press must not jump from mid-air.
        player.CoyoteStepsLeft = 0;
    }
}
