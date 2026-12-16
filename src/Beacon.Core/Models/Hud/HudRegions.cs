namespace Beacon.Core.Models.Hud;

/// <summary>The names of the HUD sheet's regions.</summary>
public static class HudRegions
{
    public const string Background = "block_dotted";
    public const string BorderTopLeft = "border_top_left";
    public const string BorderTopRight = "border_top_right";
    public const string BorderHorizontal = "border_horizontal";
    public const string BorderVertical = "border_vertical";
    public const string HeartFull = "heart_full";
    public const string HeartEmpty = "heart_empty";
    public const string LightIcon = "lighthouse";
    public const string GemFull = "gem_full";
    public const string GemEmpty = "gem_empty";

    public static string Digit(int value) => $"digit_{value}";
}
