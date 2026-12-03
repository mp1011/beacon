using Beacon.Core.Commands.Movement;

namespace Beacon.Core.Commands.Simulation;

/// <summary>Advances the game by exactly one fixed step.</summary>
public sealed class StepSimulation(MovePlayerHorizontally movePlayerHorizontally)
{
    public void Execute() => movePlayerHorizontally.Execute();
}
