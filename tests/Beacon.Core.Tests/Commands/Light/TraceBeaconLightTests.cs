namespace Beacon.Core.Tests.Commands.Light;

public class TraceBeaconLightTests
{
    private const int Far = LightMap.FalloffRadius + 10;

    private readonly TileMap _map = TestTileMaps.Open();
    private readonly LightMap _light = new();

    private void Trace(int beaconX, int beaconY)
    {
        _map.BeaconTile = new TileCoordinate(beaconX, beaconY);
        new TraceBeaconLight(_map, _light, new FindTileType(_map)).Execute();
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
        Trace(3, -2);

        Assert.Equal(0f, PathLength(3, -2));
        Assert.Equal(10f, PathLength(13, -2), 0.001f);
        Assert.Equal(MathF.Sqrt(7 * 7 + 4 * 4), PathLength(-4, 2), 0.001f);
        Assert.Equal(100f, PathLength(3, 98), 0.001f);
    }

    [Fact]
    public void LightReachesNoFurtherThanItsFalloffRadius()
    {
        Trace(0, 0);

        Assert.Equal(LightMap.FalloffRadius - 5, PathLength(LightMap.FalloffRadius - 5, 0), 0.001f);
        Assert.True(float.IsPositiveInfinity(PathLength(LightMap.FalloffRadius + 5, 0)));
        Assert.True(float.IsPositiveInfinity(PathLength(0, -Far)));
    }

    [Fact]
    public void AWallInOpenSpaceCastsAShadow()
    {
        Solid(3, -10, 3, 10);

        Trace(0, 0);

        Assert.True(float.IsPositiveInfinity(PathLength(6, 0)));
        Assert.True(float.IsPositiveInfinity(PathLength(4, 5)));
        Assert.Equal(2f, PathLength(2, 0), 0.001f);
    }

    [Fact]
    public void LightReflectsOffAFloorIntoTilesHiddenBehindAWall()
    {
        // A floor whose top face is at y = 3, and a wall at x = 5 that leaves a one-tile gap above the floor.
        Solid(-Far, 3, Far, 3);
        Solid(5, -Far, 5, 1);

        Trace(0, 0);

        // The shortest path bounces once off the floor: the distance to the target's mirror image across y = 3.
        Assert.Equal(MathF.Sqrt(10 * 10 + 5 * 5), PathLength(10, 0), 0.001f);
    }

    [Fact]
    public void ABeaconInsideASolidTileLightsNothing()
    {
        Solid(0, 0, 0, 0);

        Trace(0, 0);

        Assert.True(float.IsPositiveInfinity(PathLength(0, 0)));
        Assert.True(float.IsPositiveInfinity(PathLength(2, 0)));
    }

    [Fact]
    public void TracingAgainReplacesThePreviousLight()
    {
        Trace(0, 0);
        Trace(150, 0);

        Assert.True(float.IsPositiveInfinity(PathLength(0, 0)));
        Assert.Equal(0f, PathLength(150, 0));
    }
}
