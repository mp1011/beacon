namespace Beacon.Core.Commands.Movement;

/// <summary>Launches a body upward so that it peaks at its jump height above where it is, grounded or not.</summary>
public sealed class LaunchJump
{
    public void Execute(IJumper body) =>
        body.Velocity.Y = -SpeedToRise(body.JumpHeight * IMovable.SubpixelsPerPixel);

    // The slowest launch whose stepped arc rises that far.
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
