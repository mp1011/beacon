namespace Beacon.Core.Commands.Level;

/// <summary>
/// The unlit Beacon the player can light now: one whose box the player's body box overlaps (touching an edge is not
/// overlapping), provided they hold at least one Light Charge. Null otherwise, including at a lit Beacon.
/// </summary>
public sealed class FindBeaconToLight(TileMap tileMap, Player player, PlayerVitals vitals)
{
    public LevelBeacon? Execute()
    {
        if (vitals.LightCharges <= 0)
        {
            return null;
        }

        return tileMap.Beacons.FirstOrDefault(beacon => !beacon.Active && Overlaps(beacon));
    }

    private bool Overlaps(LevelBeacon beacon) =>
        beacon.BoxLeft < player.BoxRight && player.BoxLeft < beacon.BoxRight
        && beacon.BoxTop < player.BoxBottom && player.BoxTop < beacon.BoxBottom;
}
