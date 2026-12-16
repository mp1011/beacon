namespace Beacon.Core.Behaviors;

/// <summary>
/// Exhausted: plays Hurt once and stops moving sideways. It does not flap (only its flying states run <see cref="FlapWings"/>), so gravity drops it to the floor, where it lies until its stamina has recovered. It does not bounce.
/// </summary>
public sealed class RestBehavior : IBehaviorState<JawBat>
{
    public void OnStateEnter(JawBat enemy)
    {
        enemy.Play(EnemyAnimations.Hurt, loops: false);
        enemy.Velocity.X = 0;
    }

    public void OnStateUpdate(JawBat enemy)
    {
    }
}
