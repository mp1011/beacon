namespace Beacon.Core.Commands.Movement;

/// <summary>
/// Launches the player on a jump press, forgiving presses that are slightly early or late: a press is remembered for
/// <see cref="Player.JumpBufferSteps"/> steps until the player lands, and the player may still jump for
/// <see cref="Player.CoyoteSteps"/> steps after leaving the ground. A crouching player cannot jump.
/// </summary>
public sealed class StartPlayerJump(Player player, InputState input, LaunchJump launchJump)
{
    public void Execute()
    {
        if (input.JumpPressed)
        {
            // One more than the window, as the step of the press itself is counted down too.
            player.JumpBufferStepsLeft = Player.JumpBufferSteps + 1;
            input.JumpPressed = false;
        }

        if (player.IsCrouching)
        {
            // Dropped rather than buffered, so standing up never launches a stale jump.
            player.JumpBufferStepsLeft = 0;
        }

        var grounded = player.Collision.IsGrounded;
        if (grounded)
        {
            player.CoyoteStepsLeft = Player.CoyoteSteps;
        }

        if (player.JumpBufferStepsLeft > 0 && (grounded || player.CoyoteStepsLeft > 0))
        {
            launchJump.Execute(player);
            player.JumpBufferStepsLeft = 0;
            player.CoyoteStepsLeft = 0;
            return;
        }

        player.JumpBufferStepsLeft = Math.Max(player.JumpBufferStepsLeft - 1, 0);
        if (!grounded)
        {
            player.CoyoteStepsLeft = Math.Max(player.CoyoteStepsLeft - 1, 0);
        }
    }
}
