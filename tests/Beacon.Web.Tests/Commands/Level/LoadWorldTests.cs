namespace Beacon.Web.Tests.Commands.Level;

/// <summary>Loads the world embedded in the web assembly, asserting nothing about what it holds.</summary>
public class LoadWorldTests
{
    private readonly ServiceProvider _provider =
        new ServiceCollection().AddBeaconCore().AddBeaconWeb().BuildServiceProvider();

    public LoadWorldTests() => Get<LoadEnemyTypes>().Execute();

    private T Get<T>() where T : notnull => _provider.GetRequiredService<T>();

    [Fact]
    public void PlacesThePlayerOnTheFirstBeaconOfTheEmbeddedWorld()
    {
        Get<LoadWorld>().Execute();

        var map = Get<TileMap>();
        var player = Get<Player>();
        Assert.NotEmpty(map.Regions);
        Assert.Equal(expected: map.Beacons[0].Tile, actual: map.Spawn);
        Assert.Equal(expected: map.Spawn.X * TileMap.TileSize + TileMap.TileSize / 2, actual: player.BoxCentreX);
        Assert.Equal(expected: player.BoxCentreX - Camera.ViewWidth / 2, actual: Get<Camera>().Position.X);
    }

    [Fact]
    public void LightsTheWorldFromTheEmbeddedCache()
    {
        Get<LoadWorld>().Execute();

        var first = Get<TileMap>().Beacons[0].Tile;
        Assert.Same(expected: Get<LightCache>().Windows[first], actual: Assert.Single(Get<LightMap>().Windows));
    }

    [Fact]
    public void ReturnsToTheWorldFromALevelWithItsEnemiesAndLayersGone()
    {
        Get<LoadWorld>().Execute();
        var worldLayerCount = Get<TileMap>().Layers.Count;
        Get<LoadLevel>().Execute(1);

        Get<LoadWorld>().Execute();

        Assert.Empty(Get<TileMap>().EnemySpawns);
        Assert.Equal(expected: worldLayerCount, actual: Get<TileMap>().Layers.Count);
        Assert.Empty(Get<EnemyRoster>().All);
    }
}
