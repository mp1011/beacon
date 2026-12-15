namespace Beacon.Core.Tests.Commands.Light;

public class TraceBeaconLightTests
{
    private const int Far = LightMap.FalloffRadius + 10;

    private readonly TileMap _map = TestTileMaps.Open();
    private readonly LightMap _light = new();

    private void Trace(int beaconX, int beaconY)
    {
        _map.SetBeacon(x: beaconX, y: beaconY);
        new TraceBeaconLight(tileMap: _map, lightMap: _light, findTileType: _map.TypeFinder()).Execute();
    }

    private float PathLength(int x, int y) => _light.PathLengthAt(new TileCoordinate(x, y));

    private void Solid(int x0, int y0, int x1, int y1)
    {
        for (var y = y0; y <= y1; y++)
        {
            for (var x = x0; x <= x1; x++)
            {
                _map.SetSolid(x, y);
            }
        }
    }

    [Fact]
    public void TheBeaconTileIsAtZeroAndTilesInSightAreAtTheirStraightLineDistance()
    {
        Trace(beaconX: 3, beaconY: -2);

        Assert.Equal(expected: 0f, actual: PathLength(x: 3, y: -2));
        Assert.Equal(expected: 10f, actual: PathLength(x: 13, y: -2), tolerance: 0.001f);
        Assert.Equal(expected: MathF.Sqrt(7 * 7 + 4 * 4), actual: PathLength(x: -4, y: 2), tolerance: 0.001f);
        Assert.Equal(expected: 100f, actual: PathLength(x: 3, y: 98), tolerance: 0.001f);
    }

    [Fact]
    public void LightReachesNoFurtherThanItsFalloffRadius()
    {
        Trace(beaconX: 0, beaconY: 0);

        Assert.Equal(
            expected: LightMap.FalloffRadius - 5,
            actual: PathLength(x: LightMap.FalloffRadius - 5, y: 0),
            tolerance: 0.001f
        );
        Assert.True(float.IsPositiveInfinity(PathLength(x: LightMap.FalloffRadius + 5, y: 0)));
        Assert.True(float.IsPositiveInfinity(PathLength(x: 0, y: -Far)));
    }

    [Fact]
    public void AWallInOpenSpaceCastsAShadow()
    {
        Solid(x0: 3, y0: -10, x1: 3, y1: 10);

        Trace(beaconX: 0, beaconY: 0);

        Assert.True(float.IsPositiveInfinity(PathLength(x: 6, y: 0)));
        Assert.True(float.IsPositiveInfinity(PathLength(x: 4, y: 5)));
        Assert.Equal(expected: 2f, actual: PathLength(x: 2, y: 0), tolerance: 0.001f);
    }

    [Fact]
    public void LightReflectsOffAFloorIntoTilesHiddenBehindAWall()
    {
        // A floor whose top face is at y = 3, and a wall at x = 5 that leaves a one-tile gap above the floor.
        Solid(x0: -Far, y0: 3, x1: Far, y1: 3);
        Solid(x0: 5, y0: -Far, x1: 5, y1: 1);

        Trace(beaconX: 0, beaconY: 0);

        // The shortest path bounces once off the floor: the distance to the target's mirror image across y = 3.
        Assert.Equal(expected: MathF.Sqrt(10 * 10 + 5 * 5), actual: PathLength(x: 10, y: 0), tolerance: 0.001f);
    }

    [Fact]
    public void ABeaconInsideASolidTileLightsNothing()
    {
        Solid(x0: 0, y0: 0, x1: 0, y1: 0);

        Trace(beaconX: 0, beaconY: 0);

        Assert.True(float.IsPositiveInfinity(PathLength(x: 0, y: 0)));
        Assert.True(float.IsPositiveInfinity(PathLength(x: 2, y: 0)));
    }

    [Fact]
    public void TracingAgainReplacesThePreviousLight()
    {
        Trace(beaconX: 0, beaconY: 0);
        Trace(beaconX: Far, beaconY: 0);

        Assert.True(float.IsPositiveInfinity(PathLength(x: 0, y: 0)));
        Assert.Equal(expected: 0f, actual: PathLength(x: Far, y: 0));
    }

    private void TraceAll() =>
        new TraceBeaconLight(tileMap: _map, lightMap: _light, findTileType: _map.TypeFinder()).Execute();

    [Fact]
    public void WithTwoActiveBeaconsATileTakesTheShorterPath()
    {
        _map.SetBeacon(x: 0, y: 0);
        _map.AddBeacon(x: 60, y: 0);

        TraceAll();

        Assert.Equal(expected: 10f, actual: PathLength(x: 10, y: 0), tolerance: 0.001f);
        Assert.Equal(expected: 10f, actual: PathLength(x: 50, y: 0), tolerance: 0.001f);
        Assert.Equal(expected: 0f, actual: PathLength(x: 60, y: 0));
    }

    [Fact]
    public void LightFromABeaconReachesBeyondTheFirstBeaconsWindow()
    {
        _map.SetBeacon(x: 0, y: 0);
        _map.AddBeacon(x: Far, y: 0);

        TraceAll();

        Assert.Equal(expected: 5f, actual: PathLength(x: Far + 5, y: 0), tolerance: 0.001f);
    }

    [Fact]
    public void AnInactiveBeaconContributesNothing()
    {
        _map.SetBeacon(x: 0, y: 0);
        _map.AddBeacon(x: 60, y: 0, active: false);

        TraceAll();

        Assert.Equal(expected: 50f, actual: PathLength(x: 50, y: 0), tolerance: 0.001f);
        Assert.Equal(expected: 60f, actual: PathLength(x: 60, y: 0), tolerance: 0.001f);
    }

    [Fact]
    public void WithNoActiveBeaconEveryTileIsUnreached()
    {
        _map.SetBeacon(x: 0, y: 0, active: false);

        TraceAll();

        Assert.True(float.IsPositiveInfinity(PathLength(x: 0, y: 0)));
        Assert.True(float.IsPositiveInfinity(PathLength(x: 3, y: 3)));
    }
}
