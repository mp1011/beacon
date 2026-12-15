namespace Beacon.Core.Commands.Movement;

/// <summary>Advances the physics of every actor by one fixed step, then bounces a player who landed on the orc or the JawBat. The JawBat passes through the other actors.</summary>
[ExceedsDependencyLimit("Every actor, the enemies' behaviors, the physics and what landing on each of them does.")]
public sealed class MoveActors(
    Player player,
    Orc orc,
    JawBat jawBat,
    MoveBody moveBody,
    RunOrcBehavior runOrcBehavior,
    RunJawBatBehavior runJawBatBehavior,
    MoveBodiesWithoutOverlap moveBodies,
    StompEnemy stompEnemy,
    StompJawBat stompJawBat)
{
    public void Execute()
    {
        runOrcBehavior.Execute();
        moveBodies.Execute(first: player, second: orc);
        runJawBatBehavior.Execute();
        moveBody.Execute(jawBat);
        stompEnemy.Execute();
        stompJawBat.Execute();
    }
}
