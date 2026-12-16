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

    public string? Execute(WorldGenerationSettings settings) =>
        Rules(settings).Where(rule => !rule.Holds).Select(rule => rule.Text).FirstOrDefault();

    /// <summary>Checked in order, and only as far as the first broken one.</summary>
    private static IEnumerable<(bool Holds, string Text)> Rules(WorldGenerationSettings settings)
    {
        yield return (settings.Width > 0, "width must be positive");
        yield return (settings.Width <= MaxLength, $"width cannot exceed {MaxLength}");
        yield return (settings.TopY < settings.HighestY, "topY must be above (less than) highestY");
        yield return (settings.HighestY < settings.LowestY, "highestY must be above (less than) lowestY");
        yield return (settings.LowestY < settings.BottomY, "lowestY must be above (less than) bottomY");

        // Long, because the bounds can be any two integers.
        var height = (long)settings.BottomY - settings.TopY;
        yield return (height <= MaxLength, $"topY to bottomY cannot exceed {MaxLength} tiles");
        yield return (settings.Width * height <= MaxTiles, $"the world cannot exceed {MaxTiles} tiles");
        yield return (settings.MountainWidthMin > 0, "mountainWidthMin must be positive");
        yield return (
            settings.MountainWidthMin <= settings.MountainWidthMax,
            "mountainWidthMin cannot exceed mountainWidthMax"
        );
        yield return (settings.MountainWidthMax <= MaxLength, $"mountainWidthMax cannot exceed {MaxLength}");
        yield return (settings.PeakSharpness >= 1, "peakSharpness must be at least 1");
        yield return (settings.Roughness is >= 0 and <= 1, "roughness must be from 0 to 1");
        yield return (settings.MaxStep >= 0, "maxStep cannot be negative");
        yield return (settings.MaxStep <= MaxLength, $"maxStep cannot exceed {MaxLength}");
    }
}
