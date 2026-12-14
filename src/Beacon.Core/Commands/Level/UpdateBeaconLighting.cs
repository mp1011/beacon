namespace Beacon.Core.Commands.Level;

/// <summary>
/// One fixed step of lighting a Beacon. While the player overlaps an unlit Beacon with a Light Charge in hand, that
/// Beacon is the prompt's target; each step the attack key stays held counts towards
/// <see cref="BeaconLighting.StepsRequired"/>, and the last one lights it (see <see cref="LightBeacon"/>). Releasing the
/// key, leaving the Beacon or running out of charges starts the count over. The key's press still starts the attack
/// animation as usual: the hold counts on regardless of what the player's sprite is playing.
/// </summary>
public sealed class UpdateBeaconLighting(
    FindBeaconToLight findBeaconToLight,
    InputState input,
    BeaconLighting lighting,
    LightBeacon lightBeacon)
{
    public void Execute()
    {
        var target = findBeaconToLight.Execute();
        if (target != lighting.Target)
        {
            lighting.Target = target;
            lighting.StepsHeld = 0;
        }

        if (target is null)
        {
            return;
        }

        if (!input.AttackHeld)
        {
            lighting.StepsHeld = 0;
            return;
        }

        lighting.StepsHeld++;
        if (lighting.StepsHeld >= BeaconLighting.StepsRequired)
        {
            lightBeacon.Execute(target);
            lighting.Target = null;
            lighting.StepsHeld = 0;
        }
    }
}
