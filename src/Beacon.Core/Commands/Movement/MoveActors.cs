namespace Beacon.Core.Commands.Movement;

/// <summary>
/// Runs every enemy's behavior, pushes every actor out of the tiles its frame has grown into, then advances the physics of every actor by one fixed step, then bounces a player who
/// landed on an orc, a JawBat or a Scittertooth. JawBats pass through the other actors.
/// </summary>
[ExceedsDependencyLimit("Every actor, the enemies' behavior, the physics and what landing on each kind does.")]
public sealed class MoveActors(
    Player player,
    EnemyRoster roster,
    MoveBody moveBody,
    PushOutOfTiles pushOutOfTiles,
    RunEnemyBehavior runEnemyBehavior,
    MoveBodiesWithoutOverlap moveBodies,
    StompEnemy stompEnemy,
    StompJawBat stompJawBat,
    StompScittertooth stompScittertooth)
{
    public void Execute()
    {
        runEnemyBehavior.Execute();

        // Frames changed since the last move, so their boxes may now be in a tile.
        pushOutOfTiles.Execute(body: player, player.FacingLeft);
        foreach (var enemy in roster.All)
        {
            pushOutOfTiles.Execute(body: enemy, enemy.FacingLeft);
        }

        moveBodies.Execute(first: player, others: [.. roster.Orcs, .. roster.Scittertooths]);
        foreach (var jawBat in roster.JawBats)
        {
            moveBody.Execute(jawBat);
        }

        foreach (var orc in roster.Orcs)
        {
            stompEnemy.Execute(orc);
        }

        foreach (var jawBat in roster.JawBats)
        {
            stompJawBat.Execute(jawBat);
        }

        foreach (var scittertooth in roster.Scittertooths)
        {
            stompScittertooth.Execute(scittertooth);
        }
    }
}
