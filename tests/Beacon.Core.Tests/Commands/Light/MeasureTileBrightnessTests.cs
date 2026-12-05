namespace Beacon.Core.Tests.Commands.Light;

public class MeasureTileBrightnessTests
{
    private const float Radius = LightMap.FalloffRadius;

    private readonly TileMap _map = TestTileMaps.Open();
    private readonly LightMap _light = new();

    private float Brightness(int x, int y) => new MeasureTileBrightness(_map, _light, new FindTileType(_map)).Execute(new TileCoordinate(x, y));

    private void Trace() => new TraceBeaconLight(_map, _light, new FindTileType(_map)).Execute();

    [Fact]
    public void TheBeaconTileIsFullyLitAndEmptyTilesFadeLinearlyWithTheirLightPath()
    {
        _map.BeaconTile = new TileCoordinate(2, 2);
        Trace();

        Assert.Equal(1f, Brightness(2, 2));
        Assert.Equal(1 - 30 / Radius, Brightness(32, 2), 0.0001f);
        Assert.Equal(0f, Brightness(2 + LightMap.FalloffRadius + 5, 2));
    }

    [Fact]
    public void AnEmptyTileInShadowIsDarkButASolidTileUsesItsStraightLineDistanceEvenWhenHidden()
    {
        for (var y = -10; y <= 10; y++)
        {
            _map.SetSolid(3, y);
            _map.SetSolid(8, y);
        }

        Trace();

        Assert.Equal(0f, Brightness(6, 0));
        Assert.Equal(1 - 8 / Radius, Brightness(8, 0), 0.0001f);
        Assert.Equal(1 - MathF.Sqrt(8 * 8 + 6 * 6) / Radius, Brightness(8, 6), 0.0001f);
    }

    [Fact]
    public void TilesBeyondTheTracedWindowAreDark()
    {
        Trace();

        Assert.Equal(0f, Brightness(LightMap.FalloffRadius + 30, 0));
        _map.SetSolid(LightMap.FalloffRadius + 30, 0);
        Assert.Equal(0f, Brightness(LightMap.FalloffRadius + 30, 0));
        Assert.Equal(0f, Brightness(10_000, 0)); // outside every region: solid
    }
}
