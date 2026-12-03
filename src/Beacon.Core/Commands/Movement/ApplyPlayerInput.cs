namespace Beacon.Core.Commands.Movement;

/// <summary>Turns this step's input into player velocity: walking, then any pending jump.</summary>
public sealed class ApplyPlayerInput(
    SetPlayerHorizontalVelocity setPlayerHorizontalVelocity,
    StartPlayerJump startPlayerJump)
{
    public void Execute()
    {
        setPlayerHorizontalVelocity.Execute();
        startPlayerJump.Execute();
    }
}
