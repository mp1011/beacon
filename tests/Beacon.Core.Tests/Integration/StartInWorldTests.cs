namespace Beacon.Core.Tests.Integration;

/// <summary>A saved world parsed and started, as the game does at launch.</summary>
public class StartInWorldTests
{
    [Fact]
    public void ThePlayerStandsOnTheFirstBeaconInItsLight()
    {
        var map = new TileMap().WithSheet();
        var region = TestWorlds.Region(name: "home", x: -40, y: -10);
        var beacon = new TileCoordinate(X: -30, Y: -2);
        var player = new Player();
        var light = new LightMap();
        var roster = new EnemyRoster();
        var setAside = new EnemiesSetAside();
        var world = new WorldStreaming();

        TestWorlds.Parser(map: map, world: world).Execute(
            regions: [region],
            regionFiles: new Dictionary<string, byte[]> { [region.Name] = TestWorlds.File(region) },
            beacons: [beacon]
        );
        var cache = new LightCache
        {
            Windows = new BakeLightCache(
                world,
                new BuildSolidWindow(map),
                computeKey: new ComputeBeaconLightKey(new LightSpreadTuning()),
                new TraceLightWindow(),
                new SpreadLightWindow(new LightSpreadTuning()),
                new PlanLightBake()
            )
                .Execute(beacons: [beacon], previous: []).Beacons
                .ToDictionary(keySelector: baked => baked.Tile, elementSelector: baked => baked.Window),
        };
        new StartLevel(
            new ResetActors(player, new PlayerVitals(), playerSprite: new ActorSprite(), roster),
            new SpawnActors(tileMap: map, player, roster, setAside, TestEnemyTypes.Templates(), new PlaceOnTile()),
            new CenterCameraOnPlayer(new Camera(), player),
            new PlaceNearbyRegions(tileMap: map, world, new PlaceTileRegions(map)),
            new SetAsideUnloadedEnemies(tileMap: map, world, roster, setAside),
            new PlaceBeaconsOnTiles(tileMap: map, beaconSheets: new BeaconSheets()),
            lightActiveBeacons: map.Lighter(light, world, cache),
            player,
            tileMap: map,
            new PlayerVitals()
        )
            .Execute();

        Assert.Equal(expected: beacon.X * TileMap.TileSize + TileMap.TileSize / 2, actual: player.BoxCentreX);
        Assert.Equal(expected: (beacon.Y + 1) * TileMap.TileSize, actual: player.BoxTop + player.Height);
        var distance = new MeasureLightDistance(lightMap: light);
        var brightness = new MeasureTileBrightness(distance);
        var nearby = new TileCoordinate(X: beacon.X + 2, Y: beacon.Y);
        Assert.True(brightness.Execute(nearby) > 0);
    }
}
