namespace Beacon.Core.Models.View;

/// <summary>The rectangle, in window pixels, that the virtual view is drawn into.</summary>
public readonly record struct ViewPlacement(int Width, int Height, int OffsetX, int OffsetY);
