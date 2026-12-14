namespace Beacon.Core.Commands.Level;

/// <summary>
/// Lights a Beacon: spends one Light Charge, makes the Beacon active, then traces the level's light again so it lights
/// the tiles around it. Does nothing, and returns false, when the player has no Light Charge or the Beacon is already lit.
/// </summary>
public sealed class LightBeacon(PlayerVitals vitals, TraceBeaconLight traceBeaconLight)
{
    public bool Execute(LevelBeacon beacon)
    {
        if (beacon.Active || !vitals.TrySpendLightCharge())
        {
            return false;
        }

        beacon.Active = true;
        traceBeaconLight.Execute();
        return true;
    }
}
