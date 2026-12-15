namespace Beacon.Core.Tests.Commands.Level;

public class StartLevelTests
{
    [Fact]
    public void SpawnsTheActorsCentresTheCameraPlacesTheBeaconAndTracesItsLight()
    {
        var map = new TileMap();
        var player = new Player();
        var orc = new Orc();
        var jawBat = new JawBat();
        var camera = new Camera();
        var light = new LightMap();
        var placeOnTile = new PlaceOnTile();
        TestTileMaps.TextParser(map).Execute("..B\nP.N\n###");
        player.BoxLeft = -1000;

        new StartLevel(
            new ResetActors(player, new PlayerVitals(), playerSprite: new ActorSprite(), orc, jawBat),
            new SpawnActors(tileMap: map, player, orc, jawBat, placeOnTile),
            new CenterCameraOnPlayer(camera, player),
            new PlaceBeaconsOnTiles(tileMap: map, beaconSheets: new BeaconSheets()),
            new TraceBeaconLight(tileMap: map, lightMap: light, findTileType: map.TypeFinder())
        )
            .Execute();

        Assert.Equal(expected: 2, actual: player.BoxLeft);
        Assert.Equal(expected: 2 * TileMap.TileSize + TileMap.TileSize / 2, actual: map.Beacons[0].Position.X);
        Assert.Equal(expected: player.BoxCentreX - Camera.ViewWidth / 2, actual: camera.Position.X);
        Assert.Equal(expected: 0f, actual: light.PathLengthAt(new TileCoordinate(X: 2, Y: 0)));
        Assert.Equal(
            expected: MathF.Sqrt(5),
            actual: light.PathLengthAt(new TileCoordinate(X: 0, Y: 1)),
            tolerance: 0.001f
        );
    }
}
