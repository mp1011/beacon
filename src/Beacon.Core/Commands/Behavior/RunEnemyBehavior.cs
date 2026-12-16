namespace Beacon.Core.Commands.Behavior;

/// <summary>
/// One fixed step of every enemy's stamina, then its behavior, whatever its kind. Run it before the physics. Kinds differ
/// only in their state machines, which each enemy steps itself (<see cref="IEnemy.StepBehavior"/>).
/// </summary>
public sealed class RunEnemyBehavior(EnemyRoster roster, RunBehavior runBehavior, RegulateEnemyStamina regulateEnemyStamina)
{
    public void Execute()
    {
        foreach (var enemy in roster.All)
        {
            regulateEnemyStamina.Execute(enemy);
            enemy.StepBehavior(runBehavior);
        }
    }
}
