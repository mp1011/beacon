namespace Beacon.Core.Tests.Commands.Light;

public class BakeLightCacheTests
{
    private const int Far = LightWindow.Reach + 10;

    private static readonly TileCoordinate Beacon = new(X: 0, Y: 0);

    private readonly TileMap _map = new TileMap().WithSheet();
    private readonly WorldStreaming _world = new()
    {
        // Neither region is placed on the tile map.
        Regions =
        [
            new TileRegion(origin: new TileCoordinate(X: -10, Y: -10), tiles: new int[20, 20]),
            new TileRegion(origin: new TileCoordinate(X: Far, Y: 0), tiles: new int[5, 5]),
        ],
    };

    private CachedBeaconLight Bake() => Baker().Execute(beacons: [Beacon], previous: []).Beacons.Single();

    private BakeLightCache Baker() => new(
        _world,
        new BuildSolidWindow(_map),
        computeKey: new ComputeBeaconLightKey(new LightSpreadTuning()),
        new TraceLightWindow(),
        new SpreadLightWindow(new LightSpreadTuning()),
        new PlanLightBake()
    );

    private void SetSolid(int region, int x, int y) => _world.Regions[region].Tiles[x, y] = TileSheet.WallTile;

    [Fact]
    public void TracesEachBeaconAgainstTheWorldsRegionsPlacedOrNot()
    {
        var baked = Bake();

        Assert.Equal(expected: Beacon, actual: baked.Tile);
        Assert.Equal(expected: 0f, actual: baked.Window.PathLengthAt(Beacon));
        Assert.InRange(
            actual: baked.Window.PathLengthAt(new TileCoordinate(X: 5, Y: 0)),
            low: 1f,
            high: LightMap.FalloffRadius
        );
        Assert.True(float.IsPositiveInfinity(baked.Window.PathLengthAt(new TileCoordinate(X: Far, Y: 0))));
    }

    [Fact]
    public void TheKeyChangesWithASolidTileInsideTheWindow()
    {
        var before = Bake().Key;

        SetSolid(region: 0, x: 15, y: 10);

        Assert.NotEqual(expected: before, actual: Bake().Key);
    }

    [Fact]
    public void TheKeyStaysWhenATileOutsideTheWindowChanges()
    {
        var before = Bake().Key;

        SetSolid(region: 1, x: 2, y: 2);

        Assert.Equal(expected: before, actual: Bake().Key);
    }

    [Fact]
    public void KeepsTheWindowOfAnUnchangedBeaconAndCountsWhatItDid()
    {
        var added = new TileCoordinate(X: 3, Y: 3);
        var unchanged = Bake();
        unchanged.Window.PathLengths[0] = 123f;
        var removed = unchanged with { Tile = new TileCoordinate(X: 7, Y: 7) };

        var result = Baker().Execute(beacons: [added, Beacon], previous: [unchanged, removed]);

        Assert.Equal(expected: [added, Beacon], actual: result.Beacons.Select(beacon => beacon.Tile));
        Assert.Same(expected: unchanged.Window, actual: result.Beacons[1].Window);
        Assert.Equal(expected: (1, 1, 1), actual: (result.Reused, result.Traced, result.Dropped));
    }
}
