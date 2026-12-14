namespace Beacon.Core.Commands.Simulation;

/// <summary>Advances the game by exactly one fixed step: input, then physics, then lighting a Beacon, then the view (camera and animation).</summary>
[ExceedsDependencyLimit("Each part of a step is its own command, run in a fixed order.")]
public sealed class StepSimulation(
    ApplyPlayerInput applyPlayerInput,
    ResolveAttacks resolveAttacks,
    MoveActors moveActors,
    UpdateBeaconLighting updateBeaconLighting,
    UpdateView updateView)
{
    public void Execute()
    {
        applyPlayerInput.Execute();
        resolveAttacks.Execute();
        moveActors.Execute();
        updateBeaconLighting.Execute();
        updateView.Execute();
    }
}
