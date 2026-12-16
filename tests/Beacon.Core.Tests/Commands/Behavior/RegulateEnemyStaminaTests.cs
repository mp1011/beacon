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
    private readonly DarkLevelBands _bands;
    private readonly RegulateEnemyStamina _regulate;

    public RegulateEnemyStaminaTests()
    {
        _map.SetBeacon(x: 0, y: 0);
        new TraceBeaconLight(tileMap: _map, lightMap: _light, findTileType: _map.TypeFinder()).Execute();
        _bands = new DarkLevelBands
        {
            Bands =
            [
                new(UpToDistance: 10, StaminaLimit: NearLimit),
                new(UpToDistance: null, StaminaLimit: MaxStamina * 2),
            ],
        };
        _regulate = new RegulateEnemyStamina(new FindEnemyDarkBand(
            new FindDarkLevel(
                darkLevelBands: _bands,
                new MeasureLightDistance(tileMap: _map, lightMap: _light, findTileType: _map.TypeFinder())
            )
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

    private void RecoveryMultiplierFar(float multiplier) =>
        _bands.Bands[^1] = _bands.Bands[^1] with { StaminaRecoveryMultiplier = multiplier };

    [Theory]
    [InlineData(1f, RecoveryPerSecond)]
    [InlineData(2f, 2 * RecoveryPerSecond)]
    [InlineData(0.5f, RecoveryPerSecond / 2)]
    [InlineData(0f, 0)]
    public void TheTilesRecoveryMultiplierScalesTheRate(float multiplier, int recovered)
    {
        RecoveryMultiplierFar(multiplier);
        OrcOnTile(FarX);
        _orc.Stamina = 0;

        Run(FixedStepAccumulator.StepsPerSecond);

        Assert.Equal(expected: recovered, actual: _orc.Stamina);
    }

    [Theory]
    [InlineData(1000f)]
    [InlineData(1e12f)]
    public void AHugeRecoveryMultiplierFillsStaminaInOneStep(float multiplier)
    {
        RecoveryMultiplierFar(multiplier);
        OrcOnTile(FarX);
        _orc.Stamina = 0;

        Run(1);

        Assert.Equal(expected: MaxStamina, actual: _orc.Stamina);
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
