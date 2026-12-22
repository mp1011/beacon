namespace Beacon.Core.Commands.Animation;

/// <summary>
/// Makes each active Beacon's crystal loop its bright frames and holds an inactive one's on its dull frame, starting over
/// when the Beacon changes.
/// </summary>
public sealed class SelectBeaconAnimations(TileMap tileMap)
{
    public void Execute()
    {
        foreach (var beacon in tileMap.Beacons)
        {
            var crystal = beacon.Crystal.Sprite;
            var firstFrame = beacon.Active ? BeaconAnimations.FirstLitCrystalFrame : BeaconAnimations.UnlitCrystalFrame;
            int? holdFrame = beacon.Active ? null : BeaconAnimations.UnlitCrystalFrame;
            if (crystal.LoopStartFrame == firstFrame && crystal.HoldFrame == holdFrame)
            {
                continue;
            }

            crystal.LoopStartFrame = firstFrame;
            crystal.HoldFrame = holdFrame;
            crystal.Frame = firstFrame;
            crystal.StepsOnFrame = 0;
        }
    }
}
