using Beacon.Core.Commands.Movement;
using Beacon.Core.Commands.View;

namespace Beacon.Core.Commands.Simulation;

/// <summary>Advances the game by exactly one fixed step: input and NPC behavior, then physics, then the view.</summary>
public sealed class StepSimulation(
    ApplyPlayerInput applyPlayerInput,
    DriveDummyTestNPC driveDummyTestNPC,
    MoveActors moveActors,
    FollowPlayerWithCamera followPlayerWithCamera)
{
    public void Execute()
    {
        applyPlayerInput.Execute();
        driveDummyTestNPC.Execute();
        moveActors.Execute();
        followPlayerWithCamera.Execute();
    }
}
