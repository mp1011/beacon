namespace Beacon.Web.Tests.Commands.Level;

/// <summary>Loads the levels embedded in the web assembly. No browser or raylib call is involved.</summary>
public class LoadLevelTests
{
    private readonly ServiceProvider _provider =
        new ServiceCollection().AddBeaconCore().AddBeaconWeb().BuildServiceProvider();

    public LoadLevelTests() => Get<LoadEnemyTypes>().Execute();

    private T Get<T>() where T : notnull => _provider.GetRequiredService<T>();

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void PlacesTheActorsAndCameraOnTheLoadedLevel(int number)
    {
        var player = Get<Player>();
        var camera = Get<Camera>();
        player.BoxLeft = -1000;

        Get<LoadLevel>().Execute(number);

        var spawn = Get<TileMap>().Spawn;
        Assert.NotEmpty(Get<TileMap>().Regions);
        Assert.Equal(expected: spawn.X * TileMap.TileSize + 2, actual: player.BoxLeft);
        Assert.Equal(expected: player.BoxCentreX - Camera.ViewWidth / 2, actual: camera.Position.X);
    }

    [Theory]
    [InlineData(1, 6, 16)]
    [InlineData(2, 8, 24)]
    public void TracesTheLightOfTheLoadedLevelsBeacon(int number, int beaconX, int beaconY)
    {
        Get<LoadLevel>().Execute(number);

        var beacon = new TileCoordinate(beaconX, beaconY);
        Assert.Equal(expected: beacon, actual: Assert.Single(Get<TileMap>().Beacons).Tile);
        Assert.Equal(expected: 1f, actual: Get<MeasureTileBrightness>().Execute(beacon));
    }

    [Fact]
    public void LevelTwoIsTheBitmapAndLevelOneCanBeReturnedTo()
    {
        var map = Get<TileMap>();
        Get<LoadLevel>().Execute(1);
        var firstSpawn = map.Spawn;
        var firstRegions = map.Regions.Count;

        Get<LoadLevel>().Execute(2);
        Assert.Equal(expected: new TileCoordinate(X: 12, Y: 28), actual: map.Spawn);
        var orcTile = map.EnemySpawns.First(spawn => spawn.Type == "orc").Tile;
        Assert.Equal(expected: new TileCoordinate(X: 19, Y: 25), actual: orcTile);
        Assert.Equal(expected: 16, actual: map.Regions.Count);

        Get<LoadLevel>().Execute(1);
        Assert.Equal(expected: firstSpawn, actual: map.Spawn);
        Assert.Equal(expected: firstRegions, actual: map.Regions.Count);
    }

    [Fact]
    public void RejectsAnUnknownLevelNumber() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Get<LoadLevel>().Execute(4));

    [Fact]
    public void LevelOneLoadsItsLayers()
    {
        Get<LoadLevel>().Execute(1);

        Assert.NotEmpty(Get<TileMap>().Layers);
    }

    [Fact]
    public void LevelTwoHasNoLayers()
    {
        Get<LoadLevel>().Execute(1);

        Get<LoadLevel>().Execute(2);

        Assert.Empty(Get<TileMap>().Layers);
    }
}
