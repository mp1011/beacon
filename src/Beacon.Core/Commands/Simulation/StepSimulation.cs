namespace Beacon.Core.Commands.Simulation;

/// <summary>Advances the game by exactly one fixed step: input and NPC behavior, then physics, then the view (camera and animation).</summary>
public sealed class StepSimulation(
    ApplyPlayerInput applyPlayerInput,
    DriveDummyTestNPC driveDummyTestNPC,
    MoveActors moveActors,
    UpdateView updateView)
{
    public void Execute()
    {
        applyPlayerInput.Execute();
        driveDummyTestNPC.Execute();
        moveActors.Execute();
        updateView.Execute();
    }
}
