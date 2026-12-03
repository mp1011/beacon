namespace Beacon.Core.Commands.Movement;

/// <summary>Sets the player's horizontal velocity from the held keys.</summary>
public sealed class SetPlayerHorizontalVelocity(Player player, InputState input)
{
    public void Execute()
    {
        var direction = (input.RightHeld ? 1 : 0) - (input.LeftHeld ? 1 : 0);
        player.Walk(direction);
    }
}
