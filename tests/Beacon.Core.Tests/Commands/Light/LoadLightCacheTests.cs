namespace Beacon.Core.Tests.Commands.Light;

public class LoadLightCacheTests
{
    private static readonly TileCoordinate First = new(X: 5, Y: 5);
    private static readonly TileCoordinate Second = new(X: 12, Y: 5);

    private readonly TileMap _map = new TileMap().WithSheet();
    private readonly WorldStreaming _world = new()
    {
        Regions = [new TileRegion(origin: default, tiles: new int[20, 20])],
    };
    private readonly LightCache _cache = new();

    public LoadLightCacheTests()
    {
        _map.SetBeacon(x: First.X, y: First.Y);
        _map.AddBeacon(x: Second.X, y: Second.Y, active: false);
    }

    private byte[] Bake(params TileCoordinate[] beacons) => new WriteLightCache().Execute(
        new BakeLightCache(
            _world,
            new BuildSolidWindow(_map),
            computeKey: new ComputeBeaconLightKey(new LightSpreadTuning()),
            new TraceLightWindow(),
            new SpreadLightWindow(new LightSpreadTuning()),
            new PlanLightBake()
        )
            .Execute(beacons, previous: []).Beacons
    );

    private void Load(byte[]? bytes) => new LoadLightCache(
        tileMap: _map,
        _world,
        new ReadLightCache(),
        new BuildSolidWindow(_map),
        computeKey: new ComputeBeaconLightKey(new LightSpreadTuning()),
        lightCache: _cache
    ).Execute(bytes);

    private string Refusal(byte[]? bytes)
    {
        var message = Assert.Throws<FormatException>(() => Load(bytes)).Message;
        Assert.Contains(expectedSubstring: LoadLightCache.FileName, actualString: message);
        Assert.Empty(_cache.Windows);
        return message;
    }

    [Fact]
    public void AFreshCacheLoadsEveryBeaconLitOrNot()
    {
        Load(Bake(First, Second));

        Assert.Equal(expected: 0f, actual: _cache.Windows[First].PathLengthAt(First));
        Assert.Equal(expected: 0f, actual: _cache.Windows[Second].PathLengthAt(Second));
    }

    [Fact]
    public void AMissingFileNamesABeacon() =>
        Assert.Contains(expectedSubstring: "5,5", actualString: Refusal(null));

    [Fact]
    public void AMissingBeaconIsNamed() =>
        Assert.Contains(expectedSubstring: "12,5", actualString: Refusal(Bake(First)));

    [Fact]
    public void AStaleBeaconIsNamed()
    {
        var bytes = Bake(First, Second);
        _world.Regions[0].Tiles[1, 1] = TileSheet.WallTile;

        Assert.Contains(expectedSubstring: "5,5", actualString: Refusal(bytes));
    }

    [Fact]
    public void ABrokenFileIsNamed() => Refusal([1, 2, 3]);
}
