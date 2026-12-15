namespace Beacon.Core.Commands.Simulation;

/// <summary>
/// Resolves this step's attacks, in both directions: the player's on the orc and the JawBat, then theirs on the
/// player. A player left with no health restarts the level.
/// </summary>
[ExceedsDependencyLimit("One per attack, in the order they resolve, plus what follows the player's death.")]
public sealed class ResolveAttacks(
    HitOrcWithPlayerAttack hitOrcWithPlayerAttack,
    HitJawBatWithPlayerAttack hitJawBatWithPlayerAttack,
    HurtPlayerWithOrcAttack hurtPlayerWithOrcAttack,
    HurtPlayerWithJawBatBite hurtPlayerWithJawBatBite,
    RestartLevelOnPlayerDeath restartLevelOnPlayerDeath)
{
    public void Execute()
    {
        hitOrcWithPlayerAttack.Execute();
        hitJawBatWithPlayerAttack.Execute();
        hurtPlayerWithOrcAttack.Execute();
        hurtPlayerWithJawBatBite.Execute();
        restartLevelOnPlayerDeath.Execute();
    }
}
