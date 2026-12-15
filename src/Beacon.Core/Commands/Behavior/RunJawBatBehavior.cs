namespace Beacon.Core.Commands.Behavior;

/// <summary>One fixed step of the JawBat's behavior, then its wings. Run it before the physics.</summary>
public sealed class RunJawBatBehavior(
    JawBat jawBat,
    BuildJawBatBehavior buildJawBatBehavior,
    RunBehavior runBehavior,
    FlapJawBat flapJawBat)
{
    private readonly EnemyBehaviorState<JawBat> _initial = buildJawBatBehavior.Execute();

    public void Execute()
    {
        runBehavior.Execute(enemy: jawBat, _initial);
        flapJawBat.Execute(jawBat);
    }
}
