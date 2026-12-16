namespace Beacon.WorldMapEditor.Models.Generation;

/// <summary>
/// One mountain: the column it starts at, its width from valley to valley, and the y of its first valley, its peak (half
/// way along) and its last valley.
/// </summary>
public sealed record Mountain(double Start, double Width, double StartY, double PeakY, double EndY);
