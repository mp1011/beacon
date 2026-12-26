namespace Beacon.Core.Tests.Commands.Level;

public class StartLevelTests
{
    [Fact]
    public void SpawnsTheActorsCentresTheCameraPlacesTheBeaconAndTracesItsLight()
    {
        var map = new TileMap();
        var player = new Player();
        var roster = new EnemyRoster();
        var setAside = new EnemiesSetAside();
        var camera = new Camera();
        var light = new LightMap();
        var placeOnTile = new PlaceOnTile();
        TestTileMaps.TextParser(map).Execute("..B\nP.N\n###");
        player.BoxLeft = -1000;

        new StartLevel(
            new ResetActors(player, new PlayerVitals(), playerSprite: new ActorSprite(), roster),
            new SpawnActors(tileMap: map, player, roster, setAside, TestEnemyTypes.Templates(), placeOnTile),
            new CenterCameraOnPlayer(camera, player),
            new PlaceNearbyRegions(tileMap: map, new WorldStreaming(), new PlaceTileRegions(map)),
            new SetAsideUnloadedEnemies(tileMap: map, new WorldStreaming(), roster, setAside),
            new PlaceBeaconsOnTiles(tileMap: map, beaconSheets: new BeaconSheets()),
            lightActiveBeacons: map.Lighter(light),
            player,
            tileMap: map,
            new PlayerVitals()
        )
            .Execute();

        Assert.Equal(expected: 2, actual: player.BoxLeft);
        Assert.Equal(
            expected: 2 * TileMap.TileSize + TileMap.TileSize / 2 + LevelBeacon.FootFromTileCentre.X,
            actual: map.Beacons[0].Position.X
        );
        Assert.Equal(expected: player.BoxCentreX - Camera.ViewWidth / 2, actual: camera.Position.X);
        Assert.Equal(expected: 0f, actual: light.PathLengthAt(new TileCoordinate(X: 2, Y: 0)));
        Assert.Equal(
            expected: MathF.Sqrt(5),
            actual: light.PathLengthAt(new TileCoordinate(X: 0, Y: 1)),
            tolerance: 0.001f
        );
    }
}
