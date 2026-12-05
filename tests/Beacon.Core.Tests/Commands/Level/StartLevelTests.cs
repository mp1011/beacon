namespace Beacon.Core.Tests.Commands.Level;

public class StartLevelTests
{
    [Fact]
    public void SpawnsTheActorsCentresTheCameraAndTracesTheBeaconsLight()
    {
        var map = new TileMap();
        var player = new Player();
        var npc = new DummyTestNPC();
        var camera = new Camera();
        var light = new LightMap();
        var placeOnTile = new PlaceOnTile();
        TestTileMaps.TextParser(map).Execute("..B\nP.N\n###");
        player.Position.X = -1000;

        new StartLevel(
                new SpawnActors(map, player, npc, placeOnTile),
                new CenterCameraOnPlayer(camera, player),
                new TraceBeaconLight(map, light, new FindTileType(map)))
            .Execute();

        Assert.Equal(2, player.Position.X);
        Assert.Equal(player.Position.X + player.Width / 2 - Camera.ViewWidth / 2, camera.Position.X);
        Assert.Equal(0f, light.PathLengthAt(new TileCoordinate(2, 0)));
        Assert.Equal(MathF.Sqrt(5), light.PathLengthAt(new TileCoordinate(0, 1)), 0.001f);
    }
}
