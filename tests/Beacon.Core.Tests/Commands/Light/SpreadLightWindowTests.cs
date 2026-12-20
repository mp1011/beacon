namespace Beacon.Core.Tests.Commands.Light;

/// <summary>
/// The spread of a Beacon's light through the empty tiles. Every expectation is relative (darker than, near equal to,
/// never less than), so it holds for any sensible tuning.
/// </summary>
public class SpreadLightWindowTests
{
    private readonly TileMap _map = TestTileMaps.Open(left: -5, top: -5, width: 90, height: 40);
    private readonly LightMap _light = new();

    private void Light(int beaconX, int beaconY, LightSpreadTuning? tuning = null)
    {
        _map.SetBeacon(x: beaconX, y: beaconY);
        new TraceBeaconLight(
            tileMap: _map,
            lightMap: _light,
            new BuildSolidWindow(_map),
            new TraceLightWindow(),
            new SpreadLightWindow(tuning ?? new LightSpreadTuning())
        ).Execute();
    }

    private float Distance(int x, int y) => _light.PathLengthAt(new TileCoordinate(x, y));

    /// <summary>Solid walls around the rectangle, leaving a gap at each given (x, y).</summary>
    private void Walls(int x0, int y0, int x1, int y1, (int X, int Y)[]? gaps = null)
    {
        for (var y = y0; y <= y1; y++)
        {
            for (var x = x0; x <= x1; x++)
            {
                if ((x == x0 || x == x1 || y == y0 || y == y1) && gaps?.Contains((x, y)) != true)
                {
                    _map.SetSolid(x, y);
                }
            }
        }
    }

    /// <summary>The mean light distance of the empty tiles strictly inside the rectangle's walls.</summary>
    private float MeanInside(int x0, int y0, int x1, int y1)
    {
        var values = new List<float>();
        for (var y = y0 + 1; y < y1; y++)
        {
            for (var x = x0 + 1; x < x1; x++)
            {
                values.Add(Distance(x, y));
            }
        }

        return values.Average();
    }

    [Fact]
    public void ARoomHoldingTheBeaconFillsNearlyEvenly()
    {
        Walls(x0: -1, y0: -1, x1: 20, y1: 20);

        Light(beaconX: 10, beaconY: 10);

        var nearBeacon = Distance(x: 12, y: 10);
        var farCorner = Distance(x: 0, y: 0);
        Assert.True(
            condition: farCorner < 2 * nearBeacon,
            userMessage: $"far corner {farCorner}, near the Beacon {nearBeacon}"
        );
        Assert.True(farCorner >= nearBeacon);
    }

    [Fact]
    public void ARoomBehindADoorwayIsDarkerThanTheBeaconsRoom()
    {
        Walls(x0: -1, y0: -1, x1: 20, y1: 20, gaps: [(20, 10)]);
        Walls(x0: 20, y0: -1, x1: 40, y1: 20);

        Light(beaconX: 10, beaconY: 10);

        Assert.True(MeanInside(x0: 20, y0: -1, x1: 40, y1: 20) > MeanInside(x0: -1, y0: -1, x1: 20, y1: 20));
    }

    [Fact]
    public void RoomsInAChainGetDarkerInOrder()
    {
        Walls(x0: -1, y0: -1, x1: 20, y1: 20, gaps: [(20, 10)]);
        Walls(x0: 20, y0: -1, x1: 40, y1: 20, gaps: [(20, 10), (40, 10)]);
        Walls(x0: 40, y0: -1, x1: 60, y1: 20, gaps: [(40, 10)]);

        Light(beaconX: 10, beaconY: 10);

        var first = MeanInside(x0: -1, y0: -1, x1: 20, y1: 20);
        var second = MeanInside(x0: 20, y0: -1, x1: 40, y1: 20);
        var third = MeanInside(x0: 40, y0: -1, x1: 60, y1: 20);
        Assert.True(condition: first < second && second < third, userMessage: $"{first}, {second}, {third}");
    }

    [Fact]
    public void ARegionSealedOffByAWallStaysDark()
    {
        Walls(x0: -1, y0: -1, x1: 20, y1: 20);
        Walls(x0: 20, y0: -1, x1: 40, y1: 20);

        Light(beaconX: 10, beaconY: 10);

        Assert.True(float.IsPositiveInfinity(Distance(x: 30, y: 10)));
        Assert.True(float.IsFinite(Distance(x: 15, y: 10)));
    }

    [Fact]
    public void TheBeaconTileIsAtZeroAndNoDistanceIsNegative()
    {
        Walls(x0: -1, y0: -1, x1: 20, y1: 20);

        Light(beaconX: 10, beaconY: 10);

        Assert.Equal(expected: 0f, actual: Distance(x: 10, y: 10));
        Assert.True(Distance(x: 11, y: 10) > 0f);
    }

    [Fact]
    public void SolidTilesBuriedInsideAWallAreLitAndGetDarkerWithDepth()
    {
        for (var y = 0; y <= 10; y++)
        {
            for (var x = 20; x <= 30; x++)
            {
                _map.SetSolid(x, y);
            }
        }

        Light(beaconX: 5, beaconY: 5);

        var surface = Distance(x: 20, y: 5);
        var buried = Distance(x: 22, y: 5);
        var deeper = Distance(x: 24, y: 5);
        Assert.True(float.IsFinite(surface));
        Assert.True(condition: buried > surface, userMessage: $"{surface}, {buried}");
        Assert.True(condition: deeper > buried, userMessage: $"{buried}, {deeper}");
    }

    [Fact]
    public void ALightedBeaconWithNoSpreadKeepsItsTracedLengths()
    {
        Light(beaconX: 0, beaconY: 0, tuning: new LightSpreadTuning { MaxIterations = 0 });

        Assert.Equal(expected: 10f, actual: Distance(x: 10, y: 0), tolerance: 0.001f);
    }

    [Fact]
    public void LightFallsOffAlongACorridorAndRepulsionFollowsItAway()
    {
        Walls(x0: -1, y0: -1, x1: 70, y1: 1);

        Light(beaconX: 0, beaconY: 0);

        for (var x = 1; x < 60; x++)
        {
            Assert.True(condition: Distance(x: x + 1, y: 0) >= Distance(x, y: 0), userMessage: $"x = {x}");
        }

        var orc = new Orc();
        TestLevelZero.Place(enemy: orc, tileX: 20, tileY: 0);
        new RepelEnemyFromBeacon(
            darkLevelBands: new DarkLevelBands
            {
                Bands = [new(UpToDistance: 1000, StaminaLimit: 0), new(UpToDistance: null, StaminaLimit: 100)],
                PushSpeed = 500,
            },
            measureLightDistance: new MeasureLightDistance(
                tileMap: _map,
                lightMap: _light,
                findTileType: _map.TypeFinder()
            ),
            findTileType: _map.TypeFinder()
        ).Execute(orc);
        Assert.True(orc.Velocity.X > 0);
    }

    [Fact]
    public void TheWindowHoldsTheSameLightWhetherALevelOrTheWorldCacheMakesIt()
    {
        Walls(x0: -1, y0: -1, x1: 20, y1: 20, gaps: [(20, 10)]);
        Light(beaconX: 10, beaconY: 10);
        var beacon = new TileCoordinate(X: 10, Y: 10);

        var baked = new BakeLightCache(
            new WorldStreaming { Regions = _map.Regions },
            new BuildSolidWindow(_map),
            computeKey: new ComputeBeaconLightKey(new LightSpreadTuning()),
            new TraceLightWindow(),
            new SpreadLightWindow(new LightSpreadTuning()),
            new PlanLightBake()
        ).Execute(beacons: [beacon], previous: []).Beacons[0].Window;

        Assert.Equal(expected: _light.Windows[0].PathLengths, actual: baked.PathLengths);
    }

    [Fact]
    public void TheCacheKeepsTheSpreadValues()
    {
        Walls(x0: -1, y0: -1, x1: 20, y1: 20);
        Light(beaconX: 10, beaconY: 10);
        var beacon = new TileCoordinate(X: 10, Y: 10);
        var light = new CachedBeaconLight(Tile: beacon, Key: new byte[32], _light.Windows[0]);

        var read = new ReadLightCache().Execute(new WriteLightCache().Execute([light]));

        Assert.Equal(expected: light.Window.PathLengths, actual: read[0].Window.PathLengths);
    }

    [Fact]
    public void ChangingTheTuningChangesTheLightKey()
    {
        var solid = new bool[81];
        var tile = new TileCoordinate(X: 0, Y: 0);

        var changed = new ComputeBeaconLightKey(new LightSpreadTuning { Absorption = 0.5f })
            .Execute(beacon: tile, lightVersion: 1, solid);

        Assert.NotEqual(
            expected: new ComputeBeaconLightKey(new LightSpreadTuning()).Execute(beacon: tile, lightVersion: 1, solid),
            actual: changed
        );
    }
}
