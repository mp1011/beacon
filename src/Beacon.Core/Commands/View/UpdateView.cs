namespace Beacon.Core.Commands.View;

/// <summary>What the player sees after a fixed step's physics: the camera follows, then the sprites animate.</summary>
public sealed class UpdateView(FollowPlayerWithCamera followPlayerWithCamera, AdvancePlayerAnimation advancePlayerAnimation)
{
    public void Execute()
    {
        followPlayerWithCamera.Execute();
        advancePlayerAnimation.Execute();
    }
}
