namespace Beacon.Core.Tests;

/// <summary>
/// Six bands each <see cref="BandWidth"/> tiles of light distance wide, over an open map lit from a Beacon on the origin.
/// </summary>
internal static class TestDarkLevels
{
    public const int BandWidth = 10;

    public static DarkLevelBands Bands() => new()
    {
        Bands = Enumerable.Range(start: 0, count: DarkLevelBands.BandCount)
            .Select(level => new DarkLevelBand(
                UpToDistance: level == DarkLevelBands.MaxLevel ? null : (level + 1) * BandWidth,
                StaminaLimit: level
            ))
            .ToList(),
    };

    public static FindDarkLevel Finder(DarkLevelBands bands)
    {
        var map = TestTileMaps.Open();
        var light = new LightMap();
        map.SetBeacon(x: 0, y: 0);
        new TraceBeaconLight(tileMap: map, lightMap: light, findTileType: map.TypeFinder()).Execute();
        return new FindDarkLevel(
            darkLevelBands: bands,
            new MeasureLightDistance(tileMap: map, lightMap: light, findTileType: map.TypeFinder())
        );
    }
}
