namespace Beacon.Core.Commands.Movement;

/// <summary>
/// One fixed step of the JawBat's wings, while it plays Flying. Each time the animation reaches
/// <see cref="JawBat.FlapFrame"/> it is boosted upward once. Gravity still applies, so how often it flaps decides
/// whether it climbs: every step the frames are shortened when it is below its target and lengthened when above.
/// </summary>
public sealed class FlapJawBat
{
    public void Execute(JawBat jawBat)
    {
        var sprite = jawBat.Sprite;
        if (sprite.Animation != EnemyAnimations.Flying)
        {
            jawBat.HasFlapped = false;
            return;
        }

        if (sprite.Frame != JawBat.FlapFrame)
        {
            jawBat.HasFlapped = false;
        }
        else if (!jawBat.HasFlapped)
        {
            jawBat.HasFlapped = true;
            jawBat.Velocity.Y = -jawBat.FlapBoost;
        }

        var below = jawBat.Position.Y - jawBat.TargetPosition.Y;
        sprite.FrameDurationOverride = Math.Clamp(
            value: jawBat.HoverFlapDuration - below / jawBat.PixelsPerFlapStep,
            min: jawBat.MinFlapDuration,
            max: jawBat.MaxFlapDuration
        );
    }
}
