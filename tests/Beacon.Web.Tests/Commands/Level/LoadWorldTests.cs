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
    public void ReturnsToTheWorldFromALevelWithTheWorldsOwnEnemiesAndLayers()
    {
        Get<LoadWorld>().Execute();
        var worldLayerCount = Get<TileMap>().Layers.Count;
        var worldSpawns = Get<TileMap>().EnemySpawns;
        var enemiesInPlay = Get<EnemyRoster>().All.Count();
        Get<LoadLevel>().Execute(1);

        Get<LoadWorld>().Execute();

        Assert.Equal(expected: worldSpawns, actual: Get<TileMap>().EnemySpawns);
        Assert.Equal(expected: worldLayerCount, actual: Get<TileMap>().Layers.Count);
        Assert.Equal(expected: enemiesInPlay, actual: Get<EnemyRoster>().All.Count());
    }

    [Fact]
    public void LoadsEverySetTheShippedRegionFilesUse()
    {
        Get<LoadWorld>().Execute();

        var map = Get<TileMap>();
        Assert.Contains(expected: TileSheet.DefaultName, collection: map.Sheets.Keys);
        var used = map.Regions.SelectMany(region => region.Sheets).Concat(map.Layers.SelectMany(layer => layer.SheetNames));
        Assert.All(
            collection: used.Distinct().Where(name => name != TileSheet.DefaultName),
            action: name => Assert.True(condition: map.Sheets.ContainsKey(name), userMessage: $"{name} is loaded")
        );
    }

    [Fact]
    public void ASetThatIsNotEmbeddedFailsTheLoadNamingIt()
    {
        var exception = Assert.Throws<FormatException>(() => Get<LoadTileSheet>().Execute(["tiles", "nonexistent_set"]));

        Assert.Contains(expectedSubstring: "'nonexistent_set'", actualString: exception.Message);
    }
}
