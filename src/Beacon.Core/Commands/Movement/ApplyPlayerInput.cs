namespace Beacon.Core.Commands.Movement;

/// <summary>Turns this step's input into player velocity: walking and facing, then any pending jump.</summary>
public sealed class ApplyPlayerInput(
    SetPlayerHorizontalVelocity setPlayerHorizontalVelocity,
    TurnPlayer turnPlayer,
    StartPlayerJump startPlayerJump,
    CutPlayerJump cutPlayerJump)
{
    public void Execute()
    {
        setPlayerHorizontalVelocity.Execute();
        turnPlayer.Execute();
        startPlayerJump.Execute();
        cutPlayerJump.Execute();
    }
}
