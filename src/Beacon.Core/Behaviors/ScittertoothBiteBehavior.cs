namespace Beacon.Core.Behaviors;

/// <summary>
/// The Scittertooth's bite: <see cref="MeleeAttackBehavior"/>, but on the frame its jaws first open it lunges forward at
/// <see cref="Scittertooth.BiteLungeSpeed"/>, so the bite reaches a player just out of reach. It does not lunge off a ledge.
/// The Dark Level does not slow the lunge: the distance it bites from is not scaled either, so the bite would fall short.
/// </summary>
public sealed class ScittertoothBiteBehavior(MeleeAttackBehavior swing, IsLedgeAhead isLedgeAhead)
    : IBehaviorState<Scittertooth>
{
    public void OnStateEnter(Scittertooth enemy) => swing.OnStateEnter(enemy);

    public void OnStateUpdate(Scittertooth enemy)
    {
        swing.OnStateUpdate(enemy);
        if (enemy.Sprite.Frame != enemy.OpenJawFrame || enemy.Sprite.Finished || !enemy.Collision.IsGrounded)
        {
            return;
        }

        var direction = enemy.FacingLeft ? -1 : 1;
        var distance = enemy.BiteLungeSpeed / IMovable.SubpixelsPerPixel + 1; // rounded up: the most one step can cover
        if (!isLedgeAhead.Execute(body: enemy, direction, distance))
        {
            enemy.Velocity.X = direction * enemy.BiteLungeSpeed;
        }
    }

    public void OnStateExit(Scittertooth enemy) => swing.OnStateExit(enemy);
}
