namespace Beacon.SpriteStabilizer.Models.Options;

/// <summary>One run, as given on the command line.</summary>
public sealed record StabilizerOptions(StabilizerCommand Command, string SheetPath, string Animation)
{
    /// <summary>Where the pictures to look at go; never next to the sheet, which is shipped content.</summary>
    public string OutputFolder { get; init; } = Path.Combine(Path.GetTempPath(), "beacon-sprite-stabilizer");

    /// <summary>The frame to measure from, or null for the recipe's, else frame 0.</summary>
    public int? Keyframe { get; init; }

    /// <summary>The area to find offsets of, in the keyframe.</summary>
    public PixelRect? Area { get; init; }

    /// <summary>The recipe part to find offsets of, instead of <see cref="Area"/>.</summary>
    public string? Part { get; init; }

    /// <summary>The farthest offset tried, in pixels each way.</summary>
    public int Range { get; init; } = 4;

    /// <summary>Screen pixels per art pixel in the pictures.</summary>
    public int Scale { get; init; } = 10;
}
