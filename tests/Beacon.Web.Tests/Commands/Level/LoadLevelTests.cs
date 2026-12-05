namespace Beacon.Web.Tests.Commands.Level;

/// <summary>Loads the levels embedded in the web assembly. No browser or raylib call is involved.</summary>
public class LoadLevelTests
{
    private readonly ServiceProvider _provider =
        new ServiceCollection().AddBeaconCore().AddBeaconWeb().BuildServiceProvider();

    private T Get<T>() where T : notnull => _provider.GetRequiredService<T>();

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public void PlacesTheActorsAndCameraOnTheLoadedLevel(int number)
    {
        var player = Get<Player>();
        var camera = Get<Camera>();
        player.Position.X = -1000;

        Get<LoadLevel>().Execute(number);

        var spawn = Get<TileMap>().Spawn;
        Assert.NotEmpty(Get<TileMap>().Regions);
        Assert.Equal(spawn.X * TileMap.TileSize + 2, player.Position.X);
        Assert.Equal(player.Position.X + player.Width / 2 - Camera.ViewWidth / 2, camera.Position.X);
    }

    [Theory]
    [InlineData(1, 6, 16)]
    [InlineData(2, 8, 24)]
    public void TracesTheLightOfTheLoadedLevelsBeacon(int number, int beaconX, int beaconY)
    {
        Get<LoadLevel>().Execute(number);

        var beacon = new TileCoordinate(beaconX, beaconY);
        Assert.Equal(beacon, Get<TileMap>().BeaconTile);
        Assert.Equal(1f, Get<MeasureTileBrightness>().Execute(beacon));
    }

    [Fact]
    public void LevelTwoIsTheBitmapAndLevelOneCanBeReturnedTo()
    {
        var map = Get<TileMap>();
        Get<LoadLevel>().Execute(1);
        var firstSpawn = map.Spawn;
        var firstRegions = map.Regions.Count;

        Get<LoadLevel>().Execute(2);
        Assert.Equal(new TileCoordinate(12, 28), map.Spawn);
        Assert.Equal(new TileCoordinate(19, 25), map.NpcSpawn);
        Assert.Equal(16, map.Regions.Count);

        Get<LoadLevel>().Execute(1);
        Assert.Equal(firstSpawn, map.Spawn);
        Assert.Equal(firstRegions, map.Regions.Count);
    }

    [Fact]
    public void RejectsAnUnknownLevelNumber() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Get<LoadLevel>().Execute(3));
}
