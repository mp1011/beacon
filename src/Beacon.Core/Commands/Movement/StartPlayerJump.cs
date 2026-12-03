using Beacon.Core.Interfaces.Spatial;
using Beacon.Core.Models.Actors;
using Beacon.Core.Models.Input;

namespace Beacon.Core.Commands.Movement;

/// <summary>Consumes a pending jump press, launching the player if grounded. A press in the air is discarded.</summary>
public sealed class StartPlayerJump(Player player, InputState input)
{
    // The slowest launch whose stepped arc peaks at JumpHeight.
    private static readonly int LaunchSpeed = SpeedToRise(Player.JumpHeight * IMovable.SubpixelsPerPixel);

    public void Execute()
    {
        if (input.JumpPressed && player.IsGrounded)
        {
            player.VelocityY = -LaunchSpeed;
        }

        input.JumpPressed = false;
    }

    private static int SpeedToRise(int height)
    {
        var speed = 0;
        while (RiseFrom(speed) < height)
        {
            speed++;
        }

        return speed;
    }

    /// <summary>Subpixels climbed from a launch speed, given that gravity is applied before each step's movement.</summary>
    private static int RiseFrom(int speed)
    {
        var steps = speed / ApplyGravity.Gravity;
        return steps * speed - ApplyGravity.Gravity * steps * (steps + 1) / 2;
    }
}
