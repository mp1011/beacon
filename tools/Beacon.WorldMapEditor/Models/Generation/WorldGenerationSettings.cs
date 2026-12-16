namespace Beacon.WorldMapEditor.Models.Generation;

/// <summary>
/// What the world is generated from (<c>Content/Config/world_generation.json</c>). Lengths are tiles, Y is down and sea
/// level is y = 0. The world spans x = 0..<see cref="Width"/>-1 and y = <see cref="TopY"/>..<see cref="BottomY"/>-1.
/// </summary>
public sealed record WorldGenerationSettings(
    int Seed,
    int Width,
    int TopY,
    int BottomY,
    int MinSurfaceY,
    int MaxSurfaceY,
    int SeaFloorY,
    int MountainCount,
    int MountainMinSpacing,
    int MountainWidthMin,
    int MountainWidthMax,
    int MountainHeightMin,
    int MountainHeightMax,
    double PeakSharpness,
    double RoughnessAmplitude,
    double RoughnessWavelength,
    int RoughnessOctaves,
    int MaxStep
);
