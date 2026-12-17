namespace Beacon.Core.Tests.Commands.Light;

public class MeasureTileBrightnessTests
{
    private const float Radius = LightMap.FalloffRadius;

    private readonly TileMap _map = TestTileMaps.Open();
    private readonly LightMap _light = new();

    public MeasureTileBrightnessTests() => _map.SetBeacon(x: 0, y: 0);

    private float Brightness(int x, int y) => new MeasureTileBrightness(new MeasureLightDistance(
        tileMap: _map,
        lightMap: _light,
        findTileType: _map.TypeFinder()
    )).Execute(new TileCoordinate(x, y));

    private void Trace() => _map.Tracer(_light).Execute();

    [Fact]
    public void TheBeaconTileIsFullyLitAndEmptyTilesFadeLinearlyWithTheirLightPath()
    {
        _map.SetBeacon(x: 2, y: 2);
        Trace();

        Assert.Equal(expected: 1f, actual: Brightness(x: 2, y: 2));
        Assert.Equal(expected: 1 - 30 / Radius, actual: Brightness(x: 32, y: 2), tolerance: 0.0001f);
        Assert.Equal(expected: 0f, actual: Brightness(x: 2 + LightMap.FalloffRadius + 5, y: 2));
    }

    [Fact]
    public void AnEmptyTileInShadowIsDarkAndASolidTileHiddenFromTheBeaconIsDarkToo()
    {
        for (var y = -10; y <= 10; y++)
        {
            _map.SetSolid(x: 3, y);
            _map.SetSolid(x: 8, y);
        }

        Trace();

        Assert.Equal(expected: 0f, actual: Brightness(x: 6, y: 0));
        Assert.Equal(expected: 0f, actual: Brightness(x: 8, y: 0));
    }

    [Fact]
    public void AWallLiningTheBeaconsRoomIsBrighterThanOneLiningADarkRoom()
    {
        for (var y = -10; y <= 10; y++)
        {
            _map.SetSolid(x: 6, y);
            _map.SetSolid(x: 12, y);
        }

        Trace();

        Assert.True(Brightness(x: 6, y: 0) > Brightness(x: 12, y: 0));
    }

    [Fact]
    public void TilesBeyondTheTracedWindowAreDark()
    {
        Trace();

        Assert.Equal(expected: 0f, actual: Brightness(x: LightMap.FalloffRadius + 30, y: 0));
        _map.SetSolid(x: LightMap.FalloffRadius + 30, y: 0);
        Assert.Equal(expected: 0f, actual: Brightness(x: LightMap.FalloffRadius + 30, y: 0));
        Assert.Equal(expected: 0f, actual: Brightness(x: 10_000, y: 0)); // outside every region: solid
    }
}
