namespace Beacon.Core.Commands.Behavior;

/// <summary>
/// One fixed step of every enemy, whatever its kind: what its Dark Level does to it, its behavior, then the push away
/// from a Beacon, which overrides the speed the behavior chose. Run it before the physics. Kinds differ
/// only in their state machines, which each enemy steps itself (<see cref="IEnemy.StepBehavior"/>).
/// </summary>
public sealed class RunEnemyBehavior(
    EnemyRoster roster,
    RunBehavior runBehavior,
    ApplyDarkLevelToEnemy applyDarkLevelToEnemy,
    RepelEnemyFromBeacon repelEnemyFromBeacon
)
{
    public void Execute()
    {
        foreach (var enemy in roster.All)
        {
            applyDarkLevelToEnemy.Execute(enemy);
            enemy.StepBehavior(runBehavior);
            repelEnemyFromBeacon.Execute(enemy);
        }
    }
}
