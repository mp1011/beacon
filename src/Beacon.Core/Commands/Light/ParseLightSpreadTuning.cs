namespace Beacon.Core.Commands.Light;

/// <summary>
/// Reads the light spread JSON (<c>{ "absorption": 0.002, "distanceScale": 22, "tolerance": 1e-6, "maxIterations": 3000 }</c>)
/// into <see cref="LightSpreadTuning"/>. Throws <see cref="FormatException"/> unless absorption, distance scale and
/// tolerance are above 0 and the iteration count is not negative.
/// </summary>
public sealed class ParseLightSpreadTuning(LightSpreadTuning tuning)
{
    public void Execute(string json)
    {
        using var document = JsonDocument.Parse(json);
        var root = document.RootElement;
        var absorption = root.GetProperty("absorption").GetSingle();
        var distanceScale = root.GetProperty("distanceScale").GetSingle();
        var tolerance = root.GetProperty("tolerance").GetSingle();
        var maxIterations = root.GetProperty("maxIterations").GetInt32();
        if (absorption <= 0 || distanceScale <= 0 || tolerance <= 0 || maxIterations < 0)
        {
            throw new FormatException(
                "Light spread needs absorption, distanceScale and tolerance above 0, and a maxIterations of at least 0."
            );
        }

        tuning.Absorption = absorption;
        tuning.DistanceScale = distanceScale;
        tuning.Tolerance = tolerance;
        tuning.MaxIterations = maxIterations;
    }
}
