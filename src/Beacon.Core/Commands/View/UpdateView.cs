namespace Beacon.Core.Commands.View;

/// <summary>What the player sees after a fixed step's physics: the camera follows, then the sprites (the player's, the orc's and the Beacon's) animate.</summary>
[ExceedsDependencyLimit("The camera and each sprite's animation are separate steps, run in a fixed order.")]
public sealed class UpdateView(
    FollowPlayerWithCamera followPlayerWithCamera,
    SelectPlayerAnimation selectPlayerAnimation,
    AdvanceActorAnimation advanceActorAnimation,
    AdvanceOrcAnimation advanceOrcAnimation,
    SelectBeaconAnimations selectBeaconAnimations,
    AdvanceBeaconAnimation advanceBeaconAnimation)
{
    public void Execute()
    {
        followPlayerWithCamera.Execute();
        selectPlayerAnimation.Execute();
        advanceActorAnimation.Execute();
        advanceOrcAnimation.Execute();
        selectBeaconAnimations.Execute();
        advanceBeaconAnimation.Execute();
    }
}
