namespace Beacon.Core.Commands.Animation;

/// <summary>One fixed step of every Beacon's animation, played the same way as an actor's (see <see cref="AdvanceActorAnimation"/>).</summary>
public sealed class AdvanceBeaconAnimation(TileMap tileMap)
{
    public void Execute()
    {
        foreach (var beacon in tileMap.Beacons)
        {
            new AdvanceActorAnimation(beacon.Sprite).Execute();
        }
    }
}
