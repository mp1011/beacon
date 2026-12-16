namespace Beacon.WorldMapEditor.Commands.Generation;

/// <summary>
/// The first rule the settings break, or null. The config file and the panel share these rules. The size limits keep a
/// mistyped number from asking for a world that cannot be generated.
/// </summary>
public sealed class ValidateWorldGenerationSettings
{
    /// <summary>The most tiles on either axis, and the largest step.</summary>
    public const int MaxLength = 65536;

    public const int MaxTiles = 1 << 24;

    public const int MaxMountains = 1000;

    public string? Execute(WorldGenerationSettings settings) =>
        Rules(settings).Where(rule => !rule.Holds).Select(rule => rule.Text).FirstOrDefault();

    /// <summary>Checked in order, and only as far as the first broken one.</summary>
    private static IEnumerable<(bool Holds, string Text)> Rules(WorldGenerationSettings settings)
    {
        yield return (settings.Width > 0, "width must be positive");
        yield return (settings.Width <= MaxLength, $"width cannot exceed {MaxLength}");
        yield return (settings.TopY < settings.MinSurfaceY, "topY must be above (less than) minSurfaceY");
        yield return (settings.MinSurfaceY <= settings.MaxSurfaceY, "minSurfaceY cannot exceed maxSurfaceY");
        yield return (settings.MaxSurfaceY < settings.BottomY, "maxSurfaceY must be above (less than) bottomY");

        // Long, because the bounds can be any two integers.
        var height = (long)settings.BottomY - settings.TopY;
        yield return (height <= MaxLength, $"topY to bottomY cannot exceed {MaxLength} tiles");
        yield return (settings.Width * height <= MaxTiles, $"the world cannot exceed {MaxTiles} tiles");
        yield return (settings.MountainCount > 0, "mountainCount must be positive");
        yield return (settings.MountainCount <= MaxMountains, $"mountainCount cannot exceed {MaxMountains}");
        yield return (settings.MountainMinSpacing >= 0, "mountainMinSpacing cannot be negative");
        yield return (settings.MountainWidthMin > 0, "mountainWidthMin must be positive");
        yield return (
            settings.MountainWidthMin <= settings.MountainWidthMax,
            "mountainWidthMin cannot exceed mountainWidthMax"
        );
        yield return (settings.MountainHeightMin >= 0, "mountainHeightMin cannot be negative");
        yield return (
            settings.MountainHeightMin <= settings.MountainHeightMax,
            "mountainHeightMin cannot exceed mountainHeightMax"
        );
        yield return (settings.PeakSharpness > 0, "peakSharpness must be positive");
        yield return (settings.RoughnessAmplitude >= 0, "roughnessAmplitude cannot be negative");
        yield return (settings.RoughnessWavelength > 0, "roughnessWavelength must be positive");
        yield return (settings.RoughnessOctaves > 0, "roughnessOctaves must be positive");
        yield return (settings.MaxStep >= 0, "maxStep cannot be negative");
        yield return (settings.MaxStep <= MaxLength, $"maxStep cannot exceed {MaxLength}");
    }
}
