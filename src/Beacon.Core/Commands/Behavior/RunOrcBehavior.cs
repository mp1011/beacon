namespace Beacon.Core.Commands.Behavior;

/// <summary>One fixed step of the orc's stamina, then its behavior. Run it before the physics.</summary>
public sealed class RunOrcBehavior(
    Orc orc,
    BuildOrcBehavior buildOrcBehavior,
    RunBehavior runBehavior,
    RegulateEnemyStamina regulateEnemyStamina)
{
    private readonly EnemyBehaviorState<Orc> _initial = buildOrcBehavior.Execute();

    public void Execute()
    {
        regulateEnemyStamina.Execute(orc);
        runBehavior.Execute(enemy: orc, _initial);
    }
}
