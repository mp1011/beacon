using Beacon.Core.Commands.Movement;
using Beacon.Core.Commands.View;

namespace Beacon.Core.Commands.Simulation;

/// <summary>Advances the game by exactly one fixed step: input, then physics, then the view.</summary>
public sealed class StepSimulation(
    ApplyPlayerInput applyPlayerInput,
    MovePlayer movePlayer,
    FollowPlayerWithCamera followPlayerWithCamera)
{
    public void Execute()
    {
        applyPlayerInput.Execute();
        movePlayer.Execute();
        followPlayerWithCamera.Execute();
    }
}
