namespace Beacon.Core.Commands.Movement;

/// <summary>Turns this step's input into player velocity: crouching first, then walking and facing, then jumping.</summary>
public sealed class ApplyPlayerInput(
    SetPlayerCrouch setPlayerCrouch,
    SetPlayerHorizontalVelocity setPlayerHorizontalVelocity,
    TurnPlayer turnPlayer,
    ApplyPlayerJump applyPlayerJump)
{
    public void Execute()
    {
        setPlayerCrouch.Execute();
        setPlayerHorizontalVelocity.Execute();
        turnPlayer.Execute();
        applyPlayerJump.Execute();
    }
}
