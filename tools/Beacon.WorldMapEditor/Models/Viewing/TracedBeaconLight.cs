namespace Beacon.WorldMapEditor.Models.Viewing;

/// <summary>One Beacon's light as the editor last traced it, with the solid window it was traced against.</summary>
public sealed record TracedBeaconLight(bool[] Solid, LightWindow Window);
