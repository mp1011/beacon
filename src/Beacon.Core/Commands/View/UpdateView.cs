namespace Beacon.Core.Commands.View;

/// <summary>What the player sees after a fixed step's physics: the camera follows, then the sprites animate.</summary>
public sealed class UpdateView(
    FollowPlayerWithCamera followPlayerWithCamera,
    SelectPlayerAnimation selectPlayerAnimation,
    AdvanceActorAnimation advanceActorAnimation)
{
    public void Execute()
    {
        followPlayerWithCamera.Execute();
        selectPlayerAnimation.Execute();
        advanceActorAnimation.Execute();
    }
}
