namespace Beacon.Core.Commands.Movement;

/// <summary>Advances the physics of every actor by one fixed step, then bounces a player who landed on the orc.</summary>
[ExceedsDependencyLimit("Both actors, the orc's behavior, the physics and what landing on the orc does.")]
public sealed class MoveActors(
    Player player,
    Orc orc,
    RunOrcBehavior runOrcBehavior,
    MoveBodiesWithoutOverlap moveBodies,
    StompEnemy stompEnemy)
{
    public void Execute()
    {
        runOrcBehavior.Execute();
        moveBodies.Execute(first: player, second: orc);
        stompEnemy.Execute();
    }
}
