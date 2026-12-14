namespace Beacon.Core.Tests.Commands.Behavior;

public class FindStaminaLimitTests
{
    private readonly TileMap _map = TestTileMaps.Open();
    private readonly LightMap _light = new();
    private readonly StaminaBands _bands = new();

    public FindStaminaLimitTests()
    {
        _map.SetBeacon(x: 0, y: 0);
        for (var y = -10; y <= 10; y++)
        {
            _map.SetSolid(x: -3, y); // shadow to the left of x = -3
        }

        new TraceBeaconLight(tileMap: _map, lightMap: _light, findTileType: _map.TypeFinder()).Execute();
    }

    private int Limit(int x, int y = 0) => new FindStaminaLimit(
        staminaBands: _bands,
        new MeasureLightDistance(tileMap: _map, lightMap: _light, findTileType: _map.TypeFinder())
    ).Execute(new TileCoordinate(x, y));

    [Theory]
    [InlineData(4, 5)]
    [InlineData(11, 15)]
    [InlineData(29, 15)]
    [InlineData(40, 50)]
    public void TheFirstBandReachingTheTilesLightDistanceSetsTheLimit(int x, int limit)
    {
        _bands.Bands =
        [
            new StaminaBand(UpToDistance: 10.5f, Limit: 5),
            new StaminaBand(UpToDistance: 30.5f, Limit: 15),
            new StaminaBand(UpToDistance: null, Limit: 50),
        ];

        Assert.Equal(expected: limit, actual: Limit(x));
    }

    [Fact]
    public void ATileNoLightReachesFallsInTheUnboundedBand()
    {
        _bands.Bands = [new(UpToDistance: 10.5f, Limit: 5), new(UpToDistance: null, Limit: 50)];

        Assert.Equal(expected: 50, actual: Limit(x: -6));
    }

    [Fact]
    public void BeyondEveryBoundTheLastBandHolds()
    {
        _bands.Bands = [new(UpToDistance: 10.5f, Limit: 5), new(UpToDistance: 20.5f, Limit: 15)];

        Assert.Equal(expected: 15, actual: Limit(x: 40));
    }

    [Fact]
    public void WithoutBandsNothingIsLimited()
    {
        Assert.Equal(expected: int.MaxValue, actual: Limit(x: 4));
    }
}
