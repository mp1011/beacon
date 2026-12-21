namespace Beacon.Core.Commands.Simulation;

/// <summary>
/// Resolves this step's attacks, in both directions: the player's on every orc, JawBat and Scittertooth, then theirs on the player, bites and fireballs.
/// A player left with no health restarts the level.
/// </summary>
[ExceedsDependencyLimit("The roster, one per attack in the order they resolve, plus what follows the player's death.")]
public sealed class ResolveAttacks(
    EnemyRoster roster,
    HitOrcWithPlayerAttack hitOrcWithPlayerAttack,
    HitJawBatWithPlayerAttack hitJawBatWithPlayerAttack,
    HitScittertoothWithPlayerAttack hitScittertoothWithPlayerAttack,
    HurtPlayerWithOrcAttack hurtPlayerWithOrcAttack,
    HurtPlayerWithJawBatBite hurtPlayerWithJawBatBite,
    HurtPlayerWithScittertoothBite hurtPlayerWithScittertoothBite,
    HurtPlayerWithFireball hurtPlayerWithFireball,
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

        foreach (var scittertooth in roster.Scittertooths)
        {
            hitScittertoothWithPlayerAttack.Execute(scittertooth);
        }

        foreach (var orc in roster.Orcs)
        {
            hurtPlayerWithOrcAttack.Execute(orc);
        }

        foreach (var jawBat in roster.JawBats)
        {
            hurtPlayerWithJawBatBite.Execute(jawBat);
        }

        foreach (var scittertooth in roster.Scittertooths)
        {
            hurtPlayerWithScittertoothBite.Execute(scittertooth);
        }

        foreach (var fireball in roster.Projectiles)
        {
            hurtPlayerWithFireball.Execute(fireball);
        }

        restartLevelOnPlayerDeath.Execute();
    }
}
