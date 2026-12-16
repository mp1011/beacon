namespace Beacon.Core.Commands.Simulation;

/// <summary>
/// Resolves this step's attacks, in both directions: the player's on every orc and JawBat, then theirs on the player.
/// A player left with no health restarts the level.
/// </summary>
[ExceedsDependencyLimit("The roster, one per attack in the order they resolve, plus what follows the player's death.")]
public sealed class ResolveAttacks(
    EnemyRoster roster,
    HitOrcWithPlayerAttack hitOrcWithPlayerAttack,
    HitJawBatWithPlayerAttack hitJawBatWithPlayerAttack,
    HurtPlayerWithOrcAttack hurtPlayerWithOrcAttack,
    HurtPlayerWithJawBatBite hurtPlayerWithJawBatBite,
    RestartLevelOnPlayerDeath restartLevelOnPlayerDeath)
{
    public void Execute()
    {
        foreach (var orc in roster.Orcs)
        {
            hitOrcWithPlayerAttack.Execute(orc);
        }

        foreach (var jawBat in roster.JawBats)
        {
            hitJawBatWithPlayerAttack.Execute(jawBat);
        }

        foreach (var orc in roster.Orcs)
        {
            hurtPlayerWithOrcAttack.Execute(orc);
        }

        foreach (var jawBat in roster.JawBats)
        {
            hurtPlayerWithJawBatBite.Execute(jawBat);
        }

        restartLevelOnPlayerDeath.Execute();
    }
}
