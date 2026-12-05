namespace Beacon.PixelSnap.Models.Grid;

/// <summary>A grid and how well it fits the source's edges: higher is better, about 0 means no fit.</summary>
public sealed record GridCandidate(PixelGrid Grid, double Score);
