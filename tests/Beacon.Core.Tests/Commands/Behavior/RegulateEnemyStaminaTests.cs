namespace Beacon.Core.Tests.Commands.Behavior;

public class RegulateEnemyStaminaTests
{
    private const int NearX = 3;
    private const int FarX = 50;
    private const int MaxStamina = 100;
    private const int RecoveryPerSecond = 20;
    private const int NearLimit = MaxStamina / 2;

    private readonly TileMap _map = TestTileMaps.Open();
    private readonly LightMap _light = new();
    private readonly Orc _orc = new()
    {
        MaxStamina = MaxStamina,
        Stamina = MaxStamina,
        StaminaRecoveryPerSecond = RecoveryPerSecond,
    };
    private readonly RegulateEnemyStamina _regulate;

    public RegulateEnemyStaminaTests()
    {
        _map.SetBeacon(x: 0, y: 0);
        new TraceBeaconLight(tileMap: _map, lightMap: _light, findTileType: _map.TypeFinder()).Execute();
        var bands = new StaminaBands
        {
            Bands = [new(UpToDistance: 10, Limit: NearLimit), new(UpToDistance: null, Limit: MaxStamina * 2)],
        };
        _regulate = new RegulateEnemyStamina(new FindStaminaLimit(
            staminaBands: bands,
            new MeasureLightDistance(tileMap: _map, lightMap: _light, findTileType: _map.TypeFinder())
        ));
    }

    /// <summary>Puts the orc's box centre in the middle of a tile on row 0.</summary>
    private void OrcOnTile(int x)
    {
        _orc.BoxLeft = x * TileMap.TileSize + TileMap.TileSize / 2 - _orc.Width / 2;
        _orc.BoxTop = TileMap.TileSize / 2 - _orc.Height / 2;
    }

    private void Run(int steps)
    {
        for (var i = 0; i < steps; i++)
        {
            _regulate.Execute(_orc);
        }
    }

    [Fact]
    public void NearTheBeaconTheTilesLimitCapsStaminaAndTheExcessIsLost()
    {
        OrcOnTile(NearX);

        Run(1);

        Assert.Equal(expected: (NearLimit, NearLimit), actual: (_orc.StaminaLimit, _orc.Stamina));
    }

    [Fact]
    public void FarFromTheBeaconTheNativeMaximumCapsIt()
    {
        OrcOnTile(FarX);

        Run(1);

        Assert.Equal(expected: (MaxStamina, MaxStamina), actual: (_orc.StaminaLimit, _orc.Stamina));
    }

    [Fact]
    public void RecoversItsRatePerSecond()
    {
        OrcOnTile(FarX);
        _orc.Stamina = 0;

        Run(FixedStepAccumulator.StepsPerSecond);

        Assert.Equal(expected: RecoveryPerSecond, actual: _orc.Stamina);
    }

    [Fact]
    public void RecoveryStopsAtTheLimit()
    {
        OrcOnTile(NearX);
        _orc.Stamina = NearLimit - 1;

        Run(FixedStepAccumulator.StepsPerSecond * 3);

        Assert.Equal(expected: NearLimit, actual: _orc.Stamina);
    }

    [Fact]
    public void RecoveryIsNotBankedWhileAtTheLimit()
    {
        OrcOnTile(FarX);
        Run(FixedStepAccumulator.StepsPerSecond * 3);
        _orc.Stamina = 0;

        Run(1);

        Assert.InRange(actual: _orc.Stamina, low: 0, high: 1);
    }
}
