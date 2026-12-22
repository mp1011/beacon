namespace Beacon.Core.Commands.Animation;

/// <summary>
/// One fixed step of an actor's animation, which loops unless the sprite says otherwise. Run it after the animation is
/// selected and before drawing: each frame is then shown for exactly <see cref="ActorSprite.FrameDuration"/> steps,
/// counting the step that started it. The hurt flash counts down too, whatever the animation is doing.
/// </summary>
public sealed class AdvanceActorAnimation(ActorSprite sprite)
{
    public void Execute()
    {
        if (sprite.HurtFlashStepsLeft > 0)
        {
            sprite.HurtFlashStepsLeft--;
        }

        var frameCount = sprite.Frames.Count;
        if (frameCount == 0)
        {
            return;
        }

        if (sprite.Finished || sprite.Frame >= sprite.HoldFrame)
        {
            return;
        }

        if (sprite.StepsOnFrame >= sprite.FrameDuration)
        {
            sprite.StepsOnFrame = 0;
            sprite.Frame++;
            if (sprite.Frame >= frameCount)
            {
                // A sheet with too few frames for the loop's start stays on its last one.
                sprite.Frame = Math.Min(sprite.LoopStartFrame, frameCount - 1);
            }
        }

        sprite.StepsOnFrame++;

        // Set on the last frame's final step, so the next step's selection can replace it at once.
        if (!sprite.Loops && sprite.Frame >= frameCount - 1 && sprite.StepsOnFrame >= sprite.FrameDuration)
        {
            sprite.Finished = true;
        }
    }
}
