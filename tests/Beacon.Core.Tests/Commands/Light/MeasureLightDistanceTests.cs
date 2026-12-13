namespace Beacon.Core.Tests.Commands.Light;

public class MeasureLightDistanceTests
{
    private readonly TileMap _map = TestTileMaps.Open();
    private readonly LightMap _light = new();

    private float Distance(int x, int y) => new MeasureLightDistance(
        tileMap: _map,
        lightMap: _light,
        findTileType: _map.TypeFinder()
    ).Execute(new TileCoordinate(x, y));

    private void Trace() => new TraceBeaconLight(
        tileMap: _map,
        lightMap: _light,
        findTileType: _map.TypeFinder()
    ).Execute();

    [Fact]
    public void AnEmptyTileInSightIsItsLightPathAway()
    {
        _map.BeaconTile = new TileCoordinate(X: 2, Y: 2);
        Trace();

        Assert.Equal(expected: 0f, actual: Distance(x: 2, y: 2), tolerance: 0.0001f);
        Assert.Equal(expected: 30f, actual: Distance(x: 32, y: 2), tolerance: 0.0001f);
    }

    [Fact]
    public void AnEmptyTileInShadowIsInfinitelyFarButASolidTileUsesItsStraightLineDistance()
    {
        for (var y = -10; y <= 10; y++)
        {
            _map.SetSolid(x: 3, y);
            _map.SetSolid(x: 8, y);
        }

        Trace();

        Assert.Equal(expected: float.PositiveInfinity, actual: Distance(x: 6, y: 0));
        Assert.Equal(expected: 10f, actual: Distance(x: 8, y: 6), tolerance: 0.0001f);
    }
}
