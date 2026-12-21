namespace Beacon.Core.Tests.Commands.Simulation;

/// <summary>The real Core services over an open map with a floor, and the player standing on it.</summary>
public abstract class StepSimulationFixture : IDisposable
{
    protected const int FloorTop = 10 * TileMap.TileSize;

    protected readonly ServiceProvider _provider;
    protected readonly Player _player;
    protected readonly InputState _input;
    protected readonly TileMap _map;

    /// <param name="random">What every random choice is taken from; the shared one when null.</param>
    protected StepSimulationFixture(Random? random = null)
    {
        var services = new ServiceCollection().AddBeaconCore();
        if (random is not null)
        {
            services.Replace(ServiceDescriptor.Singleton(random));
        }

        _provider = services.BuildServiceProvider();
        TestEnemyTypes.Seed(_provider);
        _player = _provider.GetRequiredService<Player>();
        _input = _provider.GetRequiredService<InputState>();
        _map = _provider.GetRequiredService<TileMap>().WithSheet();
        _provider.GetRequiredService<PlaceTileRegions>().Execute(TestTileMaps.Open().Regions);
        for (var x = 0; x < 20; x++)
        {
            Solid(x, y: 10);
        }

        _player.BoxLeft = 40;
        _player.BoxTop = FloorTop - _player.Height;
    }

    public void Dispose() => _provider.Dispose();

    protected void Solid(int x, int y) => _map.SetSolid(x, y);

    protected void Step(int count = 1)
    {
        var step = _provider.GetRequiredService<StepSimulation>();
        for (var i = 0; i < count; i++)
        {
            step.Execute();
        }
    }
}
