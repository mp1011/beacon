namespace Beacon.Core.Commands.Animation;

/// <summary>Makes each Beacon play <c>glowing</c> while active and <c>idle</c> while not, starting an animation from its first frame when it changes.</summary>
public sealed class SelectBeaconAnimations(TileMap tileMap)
{
    public void Execute()
    {
        foreach (var beacon in tileMap.Beacons)
        {
            var animation = beacon.Active ? BeaconAnimations.Glowing : BeaconAnimations.Idle;
            if (beacon.Sprite.Animation == animation)
            {
                continue;
            }

            beacon.Sprite.Animation = animation;
            beacon.Sprite.Frame = 0;
            beacon.Sprite.StepsOnFrame = 0;
        }
    }
}
