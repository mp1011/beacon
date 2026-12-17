namespace Beacon.Core.Tests.Commands.Light;

public class MeasureLightDistanceTests
{
    private readonly TileMap _map = TestTileMaps.Open();
    private readonly LightMap _light = new();

    public MeasureLightDistanceTests() => _map.SetBeacon(x: 0, y: 0);

    private float Distance(int x, int y) => new MeasureLightDistance(
        tileMap: _map,
        lightMap: _light,
        findTileType: _map.TypeFinder()
    ).Execute(new TileCoordinate(x, y));

    private void Trace() => _map.Tracer(_light).Execute();

    [Fact]
    public void AnEmptyTileInSightIsItsLightPathAway()
    {
        _map.SetBeacon(x: 2, y: 2);
        Trace();

        Assert.Equal(expected: 0f, actual: Distance(x: 2, y: 2), tolerance: 0.0001f);
        Assert.Equal(expected: 30f, actual: Distance(x: 32, y: 2), tolerance: 0.0001f);
    }

    [Fact]
    public void ASolidTileHiddenFromTheBeaconByRockIsInfinitelyFar()
    {
        for (var y = -10; y <= 10; y++)
        {
            _map.SetSolid(x: 3, y);
            _map.SetSolid(x: 8, y);
        }

        Trace();

        Assert.Equal(expected: float.PositiveInfinity, actual: Distance(x: 6, y: 0));
        Assert.Equal(expected: float.PositiveInfinity, actual: Distance(x: 8, y: 6));
    }

    [Fact]
    public void ASolidTileTakesTheNearestLitEmptyNeighbour()
    {
        _map.SetSolid(x: 5, y: 0);
        Trace();

        var expected = Math.Min(Distance(x: 4, y: 0), Math.Min(Distance(x: 4, y: 1), Distance(x: 6, y: -1)));
        Assert.Equal(expected, actual: Distance(x: 5, y: 0), tolerance: 0.0001f);
        Assert.True(float.IsFinite(Distance(x: 5, y: 0)));
    }

    [Fact]
    public void ASharedWallTakesTheLitSidesValueAndASolidTileWithNoEmptyNeighbourIsDark()
    {
        for (var y = -10; y <= 10; y++)
        {
            _map.SetSolid(x: 6, y);
            _map.SetSolid(x: 7, y);
        }

        Trace();

        Assert.True(float.IsFinite(Distance(x: 6, y: 0)));
        Assert.Equal(expected: float.PositiveInfinity, actual: Distance(x: 7, y: 0));
    }

    [Fact]
    public void ASolidTileTakesTheMinimumOverSeveralActiveBeacons()
    {
        _map.SetBeacon(x: 0, y: 0);
        _map.AddBeacon(x: 20, y: 0);
        _map.SetSolid(x: 18, y: 4);
        Trace();

        Assert.True(Distance(x: 18, y: 4) < 10f);
    }

    [Fact]
    public void WithNoActiveBeaconEveryTileIsInfinitelyFar()
    {
        _map.SetBeacon(x: 0, y: 0, active: false);
        _map.SetSolid(x: 3, y: 0);
        Trace();

        Assert.Equal(expected: float.PositiveInfinity, actual: Distance(x: 3, y: 0));
        Assert.Equal(expected: float.PositiveInfinity, actual: Distance(x: 1, y: 0));
    }
}
