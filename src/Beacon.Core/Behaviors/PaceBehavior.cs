namespace Beacon.Core.Behaviors;

/// <summary>
/// Left alone, a Scittertooth alternates between standing and pacing, each for a random time (its stats) and pacing in a
/// random direction. Its speed changes by <see cref="Scittertooth.Acceleration"/> a step, so it slides to a stop and
/// turns round through standstill. It brakes in time to stop short of a ledge, whatever its speed, and turns round there
/// and at a wall. Standing, it faces the player while they are in sight. Off the ground (fallen, or recoiled over an edge) it only slows, and paces where it lands.
/// </summary>
[ExceedsDependencyLimit("The random choices, the walk itself, the walk with its ledge check and sight of the player.")]
public sealed class PaceBehavior(
    Random random,
    SensePlayer sensePlayer,
    AccelerateWalk accelerateWalk,
    WalkShortOfLedge walkShortOfLedge) : IBehaviorState<Scittertooth>
{
    public void OnStateEnter(Scittertooth enemy)
    {
        StartStanding(enemy);
        OnStateUpdate(enemy);
    }

    public void OnStateUpdate(Scittertooth enemy)
    {
        if (enemy.Collision.IsGrounded)
        {
            PaceOnGround(enemy);
        }
        else
        {
            accelerateWalk.Execute(walker: enemy, direction: 0, acceleration: enemy.Acceleration);
        }

        if (enemy.PaceDirection != 0)
        {
            enemy.FacingLeft = enemy.PaceDirection < 0;
        }
        else if (sensePlayer.Execute(enemy) is (var offset, true) && offset != 0)
        {
            enemy.FacingLeft = offset < 0;
        }

        if (enemy.Velocity.X != 0)
        {
            enemy.KeepPlaying(EnemyAnimations.Walk);
        }
        else
        {
            enemy.KeepPlaying(EnemyAnimations.Idle);
        }
    }

    public void OnStateExit(Scittertooth enemy)
    {
    }

    private void PaceOnGround(Scittertooth enemy)
    {
        if (--enemy.PaceStepsLeft <= 0)
        {
            if (enemy.PaceDirection == 0)
            {
                StartPacing(enemy);
            }
            else
            {
                StartStanding(enemy);
            }
        }

        if (enemy.PaceDirection != 0 && enemy.Collision.HitWall)
        {
            enemy.PaceDirection = -enemy.PaceDirection;
        }

        // Too fast to stop before an edge: it only slows down, and turns round if it was heading that way.
        var stoppedFrom = walkShortOfLedge.Execute(
            walker: enemy,
            direction: enemy.PaceDirection,
            acceleration: enemy.Acceleration
        );
        if (stoppedFrom != 0 && stoppedFrom == enemy.PaceDirection)
        {
            enemy.PaceDirection = -enemy.PaceDirection;
        }
    }

    private void StartStanding(Scittertooth enemy)
    {
        enemy.PaceDirection = 0;
        enemy.PaceStepsLeft = Between(min: enemy.StandStepsMin, max: enemy.StandStepsMax);
    }

    private void StartPacing(Scittertooth enemy)
    {
        enemy.PaceDirection = random.Next(2) == 0 ? -1 : 1;
        enemy.PaceStepsLeft = Between(min: enemy.PaceStepsMin, max: enemy.PaceStepsMax);
    }

    private int Between(int min, int max) => random.Next(minValue: min, maxValue: max + 1);
}
