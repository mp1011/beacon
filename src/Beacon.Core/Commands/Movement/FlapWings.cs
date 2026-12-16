namespace Beacon.Core.Commands.Movement;

/// <summary>
/// One fixed step of a flier's wings, run by its flying states (Hover, FlyingChase and Recover), which play Flying. Each
/// time the animation reaches <see cref="IFlyer.FlapFrame"/> it is boosted upward once. Gravity still applies, so how
/// often it flaps decides whether it climbs: every step the frames are shortened when it is below its target and
/// lengthened when above. A flap costs stamina (<see cref="EnemyActions.Flap"/>); one it cannot pay for gives no boost.
/// A state that does not run it does not flap; entering a flying state from another restarts Flying at its first frame,
/// so the next showing of the flap frame lifts it again.
/// </summary>
public sealed class FlapWings
{
    public void Execute(IFlyer flyer)
    {
        var sprite = flyer.Sprite;
        if (sprite.Frame != flyer.FlapFrame)
        {
            flyer.HasFlapped = false;
        }
        else if (!flyer.HasFlapped)
        {
            flyer.HasFlapped = true;
            var cost = flyer.StaminaCosts.GetValueOrDefault(EnemyActions.Flap);
            if (flyer.Stamina >= cost)
            {
                flyer.Stamina -= cost;
                flyer.Velocity.Y = -flyer.FlapBoost;
            }
        }

        var below = flyer.Position.Y - flyer.TargetPosition.Y;
        sprite.FrameDurationOverride = Math.Clamp(
            value: flyer.HoverFlapDuration - below / flyer.PixelsPerFlapStep,
            min: flyer.MinFlapDuration,
            max: flyer.MaxFlapDuration
        );
    }
}
