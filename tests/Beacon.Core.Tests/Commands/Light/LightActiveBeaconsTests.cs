namespace Beacon.Core.Tests.Commands.Light;

public class LightActiveBeaconsTests
{
    private static readonly TileCoordinate Lit = new(X: -3, Y: -3);
    private static readonly TileCoordinate Unlit = new(X: 50, Y: 0);

    private readonly TileMap _map = TestTileMaps.Open();
    private readonly LightMap _light = new();
    private readonly WorldStreaming _world = new();

    // Lengths no trace gives, so only the cache can have put them in the light map.
    private readonly LightCache _cache = new()
    {
        Windows = new[]
        {
            TestLightCaches.Beacon(Lit, (Lit, 123f)),
            TestLightCaches.Beacon(Unlit, (Unlit, 45f)),
        }.ToDictionary(keySelector: beacon => beacon.Tile, elementSelector: beacon => beacon.Window),
    };

    public LightActiveBeaconsTests()
    {
        _map.SetBeacon(x: Lit.X, y: Lit.Y);
        _map.AddBeacon(x: Unlit.X, y: Unlit.Y, active: false);
    }

    private void Light() => _map.Lighter(_light, _world, _cache).Execute();

    private void EnterTheWorld() => _world.Loaded = _map.Regions;

    [Fact]
    public void InTheWorldTheActiveBeaconsTakeTheirCachedWindows()
    {
        EnterTheWorld();

        Light();

        Assert.Same(expected: _cache.Windows[Lit], actual: Assert.Single(_light.Windows));
        Assert.Equal(expected: 123f, actual: _light.PathLengthAt(Lit));
    }

    [Fact]
    public void LightingAnotherBeaconAddsItsCachedWindow()
    {
        EnterTheWorld();
        _map.Beacons[1].Active = true;

        Light();

        Assert.Equal(expected: 45f, actual: _light.PathLengthAt(Unlit));
    }

    [Fact]
    public void InTheWorldABeaconWithNoCachedLightThrowsRatherThanTrace()
    {
        EnterTheWorld();
        _map.SetBeacon(x: 0, y: 0);

        Assert.Throws<InvalidOperationException>(Light);
    }

    [Fact]
    public void ALevelLoadedOverAWorldIsTracedAgainstTheLevel()
    {
        _world.Regions = [new TileRegion(origin: default, tiles: new int[20, 20])];
        _world.Loaded = [];

        Light();

        // The world's one region does not reach these tiles, so only the level can have lit them.
        Assert.Equal(expected: 0f, actual: _light.PathLengthAt(Lit));
        Assert.Equal(expected: 5f, actual: _light.PathLengthAt(Lit with { X = -8 }), tolerance: 0.001f);
    }
}
