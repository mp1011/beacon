namespace Beacon.Core.Commands.Movement;

/// <summary>Launches a grounded body so that it peaks at its jump height. Does nothing in the air.</summary>
public sealed class StartJump(LaunchJump launchJump)
{
    public void Execute(IJumper body)
    {
        if (body.Collision.IsGrounded)
        {
            launchJump.Execute(body);
        }
    }
}
