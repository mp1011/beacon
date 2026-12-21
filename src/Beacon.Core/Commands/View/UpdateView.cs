namespace Beacon.Core.Commands.View;

/// <summary>What the player sees after a fixed step's physics: the camera follows, then the sprites (the player's, every enemy's and the Beacon's) animate.</summary>
[ExceedsDependencyLimit("The camera and each sprite's animation are separate steps, run in a fixed order.")]
public sealed class UpdateView(
    FollowPlayerWithCamera followPlayerWithCamera,
    SelectPlayerAnimation selectPlayerAnimation,
    AdvanceActorAnimation advanceActorAnimation,
    AdvanceEnemyAnimations advanceEnemyAnimations,
    AdvanceProjectileAnimations advanceProjectileAnimations,
    SelectBeaconAnimations selectBeaconAnimations,
    AdvanceBeaconAnimation advanceBeaconAnimation)
{
    public void Execute()
    {
        followPlayerWithCamera.Execute();
        selectPlayerAnimation.Execute();
        advanceActorAnimation.Execute();
        advanceEnemyAnimations.Execute();
        advanceProjectileAnimations.Execute();
        selectBeaconAnimations.Execute();
        advanceBeaconAnimation.Execute();
    }
}
