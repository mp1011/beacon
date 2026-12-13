namespace Beacon.Core.Models.View;

/// <summary>The rectangles, in window pixels, that the HUD panel and the world view are drawn into.</summary>
public readonly record struct ScreenPlacement(PixelRect Hud, PixelRect World);
