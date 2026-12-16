namespace Beacon.WorldMapEditor.Models.Generation;

/// <summary>One bump: the column of its peak, its width at the foot and its lift above the sea floor.</summary>
public sealed record Mountain(int Center, double Width, double Height);
