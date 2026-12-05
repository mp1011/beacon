namespace Beacon.Core.Commands.Animation;

/// <summary>One fixed step of the player's looping animation: each frame shows for <see cref="PlayerSprite.FrameSteps"/>.</summary>
public sealed class AdvancePlayerAnimation(PlayerSprite sprite)
{
    public void Execute()
    {
        var frameCount = sprite.Frames.Count;
        if (frameCount == 0)
        {
            return;
        }

        sprite.StepsOnFrame++;
        if (sprite.StepsOnFrame >= PlayerSprite.FrameSteps)
        {
            sprite.StepsOnFrame = 0;
            sprite.Frame = (sprite.Frame + 1) % frameCount;
        }
    }
}
