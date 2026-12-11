namespace Beacon.Core.Commands.Movement;

/// <summary>Advances the physics of every actor by one fixed step.</summary>
public sealed class MoveActors(Player player, Orc orc, RunOrcBehavior runOrcBehavior, MoveBodiesWithoutOverlap moveBodies)
{
    public void Execute()
    {
        runOrcBehavior.Execute();
        moveBodies.Execute(first: player, second: orc);
    }
}
