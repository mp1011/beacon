namespace Beacon.Core.Models.Level;

/// <summary>
/// The player's attempt to light a Beacon: which unlit Beacon they stand at (the one the prompt is shown for) and for how
/// many consecutive fixed steps they have held the attack key there. Changed only by
/// <see cref="Commands.Level.UpdateBeaconLighting"/>.
/// </summary>
public sealed class BeaconLighting
{
    /// <summary>Hold time to light a Beacon: three seconds of fixed steps.</summary>
    public const int StepsRequired = 3 * FixedStepAccumulator.StepsPerSecond;

    /// <summary>The unlit Beacon the player can light now, or null when no prompt is shown.</summary>
    public LevelBeacon? Target { get; set; }

    /// <summary>Consecutive steps the attack key has been held at <see cref="Target"/>.</summary>
    public int StepsHeld { get; set; }

    /// <summary>How far the hold has got, from 0 to 1.</summary>
    public float Progress => Math.Clamp(value: StepsHeld / (float)StepsRequired, min: 0f, max: 1f);
}
