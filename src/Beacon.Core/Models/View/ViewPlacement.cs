namespace Beacon.Core.Models.View;

/// <summary>Where the virtual view lands in the window: integer scale and top-left offset in window pixels.</summary>
public readonly record struct ViewPlacement(int Scale, int OffsetX, int OffsetY);
