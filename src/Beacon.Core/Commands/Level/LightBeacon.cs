namespace Beacon.Core.Commands.Level;

/// <summary>
/// Lights a Beacon: spends one Light Charge, makes the Beacon active, then lights the active Beacons again (see
/// <see cref="LightActiveBeacons"/>) so it lights the tiles around it. Does nothing, and returns false, when the player has no Light Charge or the Beacon is already lit.
/// </summary>
public sealed class LightBeacon(PlayerVitals vitals, LightActiveBeacons lightActiveBeacons)
{
    public bool Execute(LevelBeacon beacon)
    {
        if (beacon.Active || !vitals.TrySpendLightCharge())
        {
            return false;
        }

        beacon.Active = true;
        lightActiveBeacons.Execute();
        return true;
    }
}
