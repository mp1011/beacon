namespace Beacon.Core.Behaviors;

/// <summary>
/// Climbs straight up, flying, to <see cref="JawBat.RecoverHeight"/> above the ground below. No obstacle avoidance. It
/// flaps (<see cref="FlapWings"/>) on every step.
/// </summary>
public sealed class RecoverBehavior(FindGroundBelow findGroundBelow, FlapWings flapWings) : IBehaviorState<JawBat>
{
    public void OnStateEnter(JawBat enemy)
    {
        var position = new PixelPoint(enemy.Position.X, enemy.Position.Y);
        enemy.TargetPosition = position with { Y = findGroundBelow.Execute(position) - enemy.RecoverHeight };
        enemy.KeepPlaying(EnemyAnimations.Flying);
        enemy.Velocity.X = 0;
        flapWings.Execute(enemy);
    }

    public void OnStateUpdate(JawBat enemy) => flapWings.Execute(enemy);
}
