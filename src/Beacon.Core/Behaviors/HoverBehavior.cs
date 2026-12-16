namespace Beacon.Core.Behaviors;

/// <summary>
/// Flies, drifting back and forth across <see cref="ITargetSeeker.HomePosition"/> at home height, facing the way it goes.
/// It turns back at the end of its range, or when a tile stops it. It flaps (<see cref="FlapWings"/>) on every step, so only for an <see cref="IFlyer"/>.
/// </summary>
public sealed class HoverBehavior(FlapWings flapWings) : IBehaviorState<IFlyer>
{
    public void OnStateEnter(IFlyer enemy)
    {
        enemy.KeepPlaying(EnemyAnimations.Flying);
        DriftTo(enemy, side: 1);
        Face(enemy, direction: enemy.WalkTowardsTarget());
        flapWings.Execute(enemy);
    }

    public void OnStateUpdate(IFlyer enemy)
    {
        var side = Math.Sign(enemy.TargetPosition.X - enemy.HomePosition.X);
        var arrived = side * (enemy.TargetPosition.X - enemy.Position.X) <= 0;

        // It was walking last step, so no speed now means a tile stopped it.
        if (arrived || enemy.Velocity.X == 0)
        {
            DriftTo(enemy, side: -side);
        }

        Face(enemy, direction: enemy.WalkTowardsTarget());
        flapWings.Execute(enemy);
    }

    public void OnStateExit(IFlyer enemy)
    {
    }

    /// <summary>Targets the end of the drift range on one side of home.</summary>
    private static void DriftTo(IFlyer enemy, int side)
    {
        var home = enemy.HomePosition;
        enemy.TargetPosition = home with { X = home.X + side * enemy.IdleDriftRange };
    }

    private static void Face(IFlyer enemy, int direction)
    {
        if (direction != 0)
        {
            enemy.FacingLeft = direction < 0;
        }
    }
}
