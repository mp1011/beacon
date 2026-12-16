namespace Beacon.WorldMapEditor.Tests;

/// <summary>Settings and worlds of the tests' own choosing, independent of the shipped config.</summary>
internal static class TestWorlds
{
    public static WorldGenerationSettings Settings() => new(
        Seed: 7,
        Width: 400,
        TopY: -100,
        BottomY: 50,
        MinSurfaceY: -80,
        MaxSurfaceY: 40,
        SeaFloorY: 20,
        MountainCount: 3,
        MountainMinSpacing: 60,
        MountainWidthMin: 40,
        MountainWidthMax: 120,
        MountainHeightMin: 30,
        MountainHeightMax: 90,
        PeakSharpness: 1.5,
        RoughnessAmplitude: 6,
        RoughnessWavelength: 32,
        RoughnessOctaves: 3,
        MaxStep: 0
    );

    /// <summary>A world of empty tiles.</summary>
    public static WorldTiles Empty(int width, int height, int topY = 0) => new(topY, Tiles: new int[width, height]);
}
