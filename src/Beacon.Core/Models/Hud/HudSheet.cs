namespace Beacon.Core.Models.Hud;

/// <summary>The named pieces of the HUD image, each a rectangle in image pixels.</summary>
public sealed class HudSheet
{
    /// <summary>File name of the image the regions are in.</summary>
    public const string Image = "hud.pixels.png";

    public Dictionary<string, PixelRect> Regions { get; } = [];
}
