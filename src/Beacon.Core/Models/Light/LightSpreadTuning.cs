namespace Beacon.Core.Models.Light;

/// <summary>
/// The tuning of the light spread pass (see <c>SpreadLightWindow</c>), read from <c>light_spread.json</c>. The defaults
/// are the shipped values, so a level traced before the file is read behaves as the game does. Anything here that changes
/// is part of every Beacon's light key (see <c>ComputeBeaconLightKey</c>), so a retune rebakes the cache.
/// </summary>
public sealed class LightSpreadTuning
{
    /// <summary>
    /// How much light each empty tile loses to absorption per unit of light it holds, against the one unit per
    /// neighbour it exchanges. Higher values make light fade faster, so far rooms are darker and rooms are less even.
    /// </summary>
    public float Absorption { get; set; } = 0.002f;

    /// <summary>
    /// How many tiles of equivalent distance each factor of e (about 2.7) the light falls by is worth. Near the square
    /// root of 1 / <see cref="Absorption"/>, a spread tile's distance grows by about one per tile in open space.
    /// </summary>
    public float DistanceScale { get; set; } = 22f;

    /// <summary>The relaxation stops when no tile changes by more than this fraction of the Beacon tile's light.</summary>
    public float Tolerance { get; set; } = 1e-6f;

    /// <summary>The most relaxation sweeps; 0 turns the spread off and leaves the traced path lengths as they are.</summary>
    public int MaxIterations { get; set; } = 3000;
}
