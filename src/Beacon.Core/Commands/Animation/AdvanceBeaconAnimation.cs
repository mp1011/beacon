namespace Beacon.Core.Commands.Animation;

/// <summary>One fixed step of the animation of every Beacon's parts, played the same way as an actor's (see <see cref="AdvanceActorAnimation"/>).</summary>
public sealed class AdvanceBeaconAnimation(TileMap tileMap)
{
    public void Execute()
    {
        foreach (var part in tileMap.Beacons.SelectMany(beacon => beacon.Parts))
        {
            new AdvanceActorAnimation(part.Sprite).Execute();
        }
    }
}
