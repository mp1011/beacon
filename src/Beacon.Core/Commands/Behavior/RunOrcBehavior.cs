namespace Beacon.Core.Commands.Behavior;

/// <summary>One fixed step of the orc's behavior. Run it before the physics.</summary>
public sealed class RunOrcBehavior(Orc orc, BuildOrcBehavior buildOrcBehavior, RunBehavior runBehavior)
{
    private readonly EnemyBehaviorState _initial = buildOrcBehavior.Execute();

    public void Execute() => runBehavior.Execute(enemy: orc, _initial);
}
