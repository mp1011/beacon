namespace Beacon.Core.Models.Level;

/// <summary>The names of a Beacon's animations in its sprite sheet, one for each of its parts.</summary>
public static class BeaconAnimations
{
    public const string Base = "base";
    public const string Crystal = "crystal";

    /// <summary>The crystal's dull frame, the only one an unlit Beacon shows.</summary>
    public const int UnlitCrystalFrame = 0;

    /// <summary>The first of the crystal's bright frames, which a lit Beacon loops from here to the last.</summary>
    public const int FirstLitCrystalFrame = 1;
}
