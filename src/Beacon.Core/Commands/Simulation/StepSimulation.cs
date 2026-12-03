using Beacon.Core.Commands.Movement;
using Beacon.Core.Commands.View;
using Beacon.Core.Models.Actors;

namespace Beacon.Core.Commands.Simulation;

/// <summary>Advances the game by exactly one fixed step.</summary>
public sealed class StepSimulation(
    Player player,
    SetPlayerHorizontalVelocity setPlayerHorizontalVelocity,
    StartPlayerJump startPlayerJump,
    ApplyGravity applyGravity,
    MoveWithTileCollision moveWithTileCollision,
    FollowPlayerWithCamera followPlayerWithCamera)
{
    public void Execute()
    {
        setPlayerHorizontalVelocity.Execute();
        startPlayerJump.Execute();
        applyGravity.Execute(player);
        moveWithTileCollision.Execute(player);
        followPlayerWithCamera.Execute();
    }
}
