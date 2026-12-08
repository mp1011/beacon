namespace Beacon.Core.Commands.Animation;

/// <summary>One fixed step of an actor's animation, which loops unless the sprite says otherwise: each frame shows for <see cref="ActorSprite.FrameSteps"/>.</summary>
public sealed class AdvanceActorAnimation(ActorSprite sprite)
{
    public void Execute()
    {
        var frameCount = sprite.Frames.Count;
        if (frameCount == 0)
        {
            return;
        }

        if (sprite.Finished || sprite.Frame >= sprite.HoldFrame)
        {
            return;
        }

        sprite.StepsOnFrame++;
        if (sprite.StepsOnFrame < ActorSprite.FrameSteps)
        {
            return;
        }

        if (!sprite.Loops && sprite.Frame >= frameCount - 1)
        {
            sprite.Finished = true;
            return;
        }

        sprite.StepsOnFrame = 0;
        sprite.Frame = (sprite.Frame + 1) % frameCount;
    }
}
