namespace Beacon.Core.Commands.Animation;

/// <summary>One fixed step of an actor's looping animation: each frame shows for <see cref="ActorSprite.FrameSteps"/>.</summary>
public sealed class AdvanceActorAnimation(ActorSprite sprite)
{
    public void Execute()
    {
        var frameCount = sprite.Frames.Count;
        if (frameCount == 0)
        {
            return;
        }

        sprite.StepsOnFrame++;
        if (sprite.StepsOnFrame >= ActorSprite.FrameSteps)
        {
            sprite.StepsOnFrame = 0;
            sprite.Frame = (sprite.Frame + 1) % frameCount;
        }
    }
}
