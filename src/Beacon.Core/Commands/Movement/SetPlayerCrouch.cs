namespace Beacon.Core.Commands.Movement;

/// <summary>The player crouches while the down key is held on the ground.</summary>
public sealed class SetPlayerCrouch(Player player, InputState input)
{
    public void Execute() => player.IsCrouching = input.DownHeld && player.Collision.IsGrounded;
}
