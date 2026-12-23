namespace Beacon.SpriteStabilizer.Models.Sheets;

/// <summary>One animation of a sheet: each frame's data and its fixed steps on screen, in play order.</summary>
public sealed record AnimationFrames(string Name, IReadOnlyList<SpriteFrame> Frames, IReadOnlyList<int> Durations);
