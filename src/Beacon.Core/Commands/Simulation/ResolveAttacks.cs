namespace Beacon.Core.Commands.Simulation;

/// <summary>
/// Resolves this step's attacks, in both directions: the player's on the orc, then the orc's on the player. A player left
/// with no health restarts the level.
/// </summary>
public sealed class ResolveAttacks(
    HitOrcWithPlayerAttack hitOrcWithPlayerAttack,
    HurtPlayerWithOrcAttack hurtPlayerWithOrcAttack,
    RestartLevelOnPlayerDeath restartLevelOnPlayerDeath)
{
    public void Execute()
    {
        hitOrcWithPlayerAttack.Execute();
        hurtPlayerWithOrcAttack.Execute();
        restartLevelOnPlayerDeath.Execute();
    }
}
