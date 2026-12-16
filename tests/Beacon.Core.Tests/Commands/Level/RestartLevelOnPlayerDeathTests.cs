using Beacon.Core.Tests.Commands.Simulation;

namespace Beacon.Core.Tests.Commands.Level;

/// <summary>Through a whole step, over a map whose spawn tiles are apart from where the actors stand.</summary>
public sealed class RestartLevelOnPlayerDeathTests : StepSimulationFixture
{
    private readonly Orc _orc;
    private readonly PlayerVitals _vitals;

    public RestartLevelOnPlayerDeathTests()
    {
        _orc = _provider.AddOrc();
        _vitals = _provider.GetRequiredService<PlayerVitals>();
        _map.Spawn = new TileCoordinate(X: 1, Y: 9);
        _map.EnemySpawns = [TestEnemyTypes.OrcAt(x: 15, y: 9)];
        _player.BoxLeft = 100;
        _orc.BoxLeft = 200;
        _orc.BoxTop = FloorTop - _orc.Height;
    }

    [Fact]
    public void APlayerWithNoHealthLeftRestartsTheLevelAtOnce()
    {
        _vitals.Health = 0;
        _orc.Health = 0;

        Step();

        var respawned = _provider.GetRequiredService<EnemyRoster>().Orcs.Single();
        Assert.Equal(expected: (_vitals.MaxHealth, respawned.MaxHealth), actual: (_vitals.Health, respawned.Health));
        Assert.InRange(actual: _player.BoxCentreX, low: TileMap.TileSize, high: 2 * TileMap.TileSize);
        Assert.InRange(actual: respawned.BoxCentreX, low: 15 * TileMap.TileSize, high: 16 * TileMap.TileSize);
    }

    [Fact]
    public void ALivingPlayerDoesNot()
    {
        _vitals.Health = 1;

        Step();

        Assert.Equal(expected: (1, 100), actual: (_vitals.Health, _player.BoxLeft));
    }
}
