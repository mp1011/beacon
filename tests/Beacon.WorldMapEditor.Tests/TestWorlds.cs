namespace Beacon.WorldMapEditor.Tests;

/// <summary>Settings and worlds of the tests' own choosing, independent of the shipped config.</summary>
internal static class TestWorlds
{
    public static WorldGenerationSettings Settings() => new(
        Seed: 7,
        Width: 400,
        TopY: -100,
        BottomY: 50,
        HighestY: -80,
        LowestY: 40,
        MountainWidthMin: 40,
        MountainWidthMax: 120,
        PeakSharpness: 1.5,
        Roughness: 0.2,
        MaxStep: 0
    );

    /// <summary>A world of empty tiles.</summary>
    public static WorldTiles Empty(int width, int height, int topY = 0) => new(topY, Tiles: new int[width, height]);
}
