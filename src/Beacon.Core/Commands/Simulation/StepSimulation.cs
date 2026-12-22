namespace Beacon.Core.Commands.Simulation;

/// <summary>Advances the game by exactly one fixed step: input, then physics (the actors, then what they shot), then loading the world around the player and setting aside the enemies outside it, then lighting a Beacon, then the view (camera and animation), then respawning what the camera has left behind.</summary>
[ExceedsDependencyLimit("Each part of a step is its own command, run in a fixed order.")]
public sealed class StepSimulation(
    ApplyPlayerInput applyPlayerInput,
    ResolveAttacks resolveAttacks,
    MoveActors moveActors,
    MoveProjectiles moveProjectiles,
    StreamWorldRegions streamWorldRegions,
    SetAsideUnloadedEnemies setAsideUnloadedEnemies,
    UpdateBeaconLighting updateBeaconLighting,
    UpdateView updateView,
    RespawnDeadEnemies respawnDeadEnemies)
{
    public void Execute()
    {
        applyPlayerInput.Execute();
        resolveAttacks.Execute();
        moveActors.Execute();
        moveProjectiles.Execute();
        streamWorldRegions.Execute();
        setAsideUnloadedEnemies.Execute();
        updateBeaconLighting.Execute();
        updateView.Execute();
        respawnDeadEnemies.Execute();
    }
}
