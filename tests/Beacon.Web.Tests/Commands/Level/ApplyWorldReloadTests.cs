namespace Beacon.Web.Tests.Commands.Level;

/// <summary>Reloads small worlds built here; only the tile sheet is the build's.</summary>
public class ApplyWorldReloadTests
{
    private static readonly TileCoordinate First = new(X: 5, Y: 5);
    private static readonly TileCoordinate LitByPlayer = new(X: 15, Y: 5);
    private static readonly TileCoordinate NeverLit = new(X: 10, Y: 15);

    private readonly ServiceProvider _provider =
        new ServiceCollection().AddBeaconCore().AddBeaconWeb().BuildServiceProvider();

    public ApplyWorldReloadTests()
    {
        Get<LoadEnemyTypes>().Execute();
        Get<LoadWorld>().Execute(TestWorld.Files(beacons: [new TileCoordinate(X: 5, Y: 5)]));
    }

    private T Get<T>() where T : notnull => _provider.GetRequiredService<T>();

    private static Dictionary<string, byte[]> NewWorld() => TestWorld.Files(
        beacons: [new TileCoordinate(X: 12, Y: 9), new TileCoordinate(X: 3, Y: 3)],
        solid: new TileCoordinate(X: 8, Y: 5),
        secondary: true
    );

    private void PressAltM() => Get<RequestWorldReloadFromKeys>().Execute(
        isDown: key => key == KeyboardKey.LeftAlt,
        isPressed: key => key == KeyboardKey.M
    );

    private bool Reload(Dictionary<string, byte[]> files)
    {
        PressAltM();
        Get<WorldReloadState>().Archive = TestWorld.Zip(files);
        return Get<ApplyWorldReload>().Execute();
    }

    [Fact]
    public void LoadsTheNewTilesAndBeacons()
    {
        PressAltM();
        Get<WorldReloadState>().Error = "an earlier failure";
        Get<WorldReloadState>().Archive = TestWorld.Zip(NewWorld());

        Assert.True(Get<ApplyWorldReload>().Execute());

        var map = Get<TileMap>();
        Assert.Equal(expected: TileSheet.WallTile, actual: map.Regions[0].Tiles[8, 5]);
        Assert.Equal(
            expected: [new TileCoordinate(X: 12, Y: 9), new TileCoordinate(X: 3, Y: 3)],
            actual: map.Beacons.Select(beacon => beacon.Tile)
        );
        Assert.Single(map.Layers);
        Assert.Null(Get<WorldReloadState>().Error);
        Assert.Null(Get<WorldReloadState>().Archive);
    }

    public static TheoryData<string, string> BrokenFiles => new()
    {
        { "regions.json", "regions.json" },
        { "Regions/home.region", "home.region" },
        { "Regions/back.secondary", "back.secondary" },
        { "beacons.light", "beacons.light" },
    };

    [Theory]
    [MemberData(nameof(BrokenFiles))]
    public void AWorldThatCannotBeLoadedKeepsTheOldOneAndSaysWhy(string file, string named)
    {
        var files = NewWorld();
        files[file] = [1, 2, 3];
        AssertKeepsTheOldWorld(files, named);
    }

    [Fact]
    public void LightForAnotherMapKeepsTheOldWorld()
    {
        var files = NewWorld();
        files["beacons.light"] = TestWorld.Files(beacons: [new TileCoordinate(X: 5, Y: 5)])["beacons.light"];

        AssertKeepsTheOldWorld(files, named: "beacons.light");
    }

    [Fact]
    public void BytesThatAreNoZipKeepTheOldWorld()
    {
        PressAltM();
        Get<WorldReloadState>().Archive = [1, 2, 3];

        Assert.False(Get<ApplyWorldReload>().Execute());

        Assert.NotNull(Get<WorldReloadState>().Error);
        Assert.Single(Get<TileMap>().Beacons);
    }

    private void AssertKeepsTheOldWorld(Dictionary<string, byte[]> files, string named)
    {
        var map = Get<TileMap>();
        var (regions, beacons, layers, spawn) = (map.Regions.ToList(), map.Beacons, map.Layers, map.Spawn);
        var all = Get<WorldStreaming>().Regions;
        var left = Get<Player>().BoxLeft;

        Assert.False(Reload(files));

        Assert.Equal(expected: regions, actual: map.Regions);
        Assert.Same(expected: map.Regions, actual: Get<WorldStreaming>().Loaded);
        Assert.Same(expected: all, actual: Get<WorldStreaming>().Regions);
        Assert.Same(expected: beacons, actual: map.Beacons);
        Assert.Same(expected: layers, actual: map.Layers);
        Assert.Equal(expected: spawn, actual: map.Spawn);
        Assert.Equal(expected: left, actual: Get<Player>().BoxLeft);
        Assert.Contains(expectedSubstring: named, actualString: Get<WorldReloadState>().Error);
        Assert.Null(Get<WorldReloadState>().Files);
    }

    [Fact]
    public void AWorldFetchedBeforeThePlayerLeftForALevelIsDropped()
    {
        Get<LoadLevel>().Execute(2);
        var spawn = Get<TileMap>().Spawn;

        Assert.False(Reload(NewWorld()));

        Assert.Equal(expected: spawn, actual: Get<TileMap>().Spawn);
        Assert.Null(Get<WorldReloadState>().Archive);
    }

    [Fact]
    public void ReturningToTheWorldShowsTheReloadedOne()
    {
        Reload(NewWorld());
        Get<LoadLevel>().Execute(2);
        Get<InputState>().WorldRequested = true;

        Get<WarpToRequestedLevel>().Execute();

        Assert.Equal(expected: new TileCoordinate(X: 12, Y: 9), actual: Get<TileMap>().Spawn);
    }

    private void ReloadSuccessfully(Dictionary<string, byte[]> files) =>
        Assert.True(condition: Reload(files), userMessage: Get<WorldReloadState>().Error);

    private void LoadThreeBeaconWorld() =>
        Get<LoadWorld>().Execute(TestWorld.Files(beacons: [First, LitByPlayer, NeverLit], far: true));

    private (int X, int Y) MovePlayerTo(TileCoordinate tile)
    {
        Get<PlaceOnTile>().Execute(body: Get<Player>(), tile);
        return PlayerPosition();
    }

    private (int X, int Y) PlayerPosition() => (Get<Player>().Position.X, Get<Player>().Position.Y);

    [Fact]
    public void ThePlayerStaysWhereTheyWereWithThatRegionLoadedAndTheCameraOnThem()
    {
        LoadThreeBeaconWorld();
        var position = MovePlayerTo(new TileCoordinate(X: 110, Y: 8));

        ReloadSuccessfully(TestWorld.Files(beacons: [First], far: true));

        Assert.Equal(expected: position, actual: PlayerPosition());
        var loaded = Assert.Single(Get<TileMap>().Regions);
        Assert.Equal(expected: TestWorld.FarBounds.X, actual: loaded.Origin.X);
        var player = Get<Player>();
        Assert.Equal(expected: player.BoxCentreX - Camera.ViewWidth / 2, actual: Get<Camera>().Position.X);
        Assert.Equal(expected: player.BoxCentreY - Camera.ViewHeight / 2, actual: Get<Camera>().Position.Y);
    }

    [Fact]
    public void ThePlayerStaysWhereTheyWereEvenWhenTheNewMapIsSolidThere()
    {
        var tile = new TileCoordinate(X: 8, Y: 8);
        LoadThreeBeaconWorld();
        var position = MovePlayerTo(tile);

        ReloadSuccessfully(TestWorld.Files(beacons: [First], solid: tile));

        Assert.Equal(expected: position, actual: PlayerPosition());
    }

    [Fact]
    public void BeaconsOnTheSameTileStayLitOrUnlitAndTheLightChargesAreKept()
    {
        LoadThreeBeaconWorld();
        Get<LightBeacon>().Execute(Get<TileMap>().Beacons[1]);
        var charges = Get<PlayerVitals>().LightCharges;
        var moved = new TileCoordinate(X: 6, Y: 5);

        // The never lit Beacon is now the first, which a fresh load would light.
        ReloadSuccessfully(TestWorld.Files(beacons: [NeverLit, LitByPlayer, moved]));

        Assert.Equal(
            expected: [(NeverLit, false), (LitByPlayer, true), (moved, false)],
            actual: Get<TileMap>().Beacons.Select(beacon => (beacon.Tile, beacon.Active))
        );
        var light = Assert.Single(Get<LightMap>().Windows);
        Assert.Equal(expected: LightWindow.OriginAround(LitByPlayer), actual: light.Origin);
        Assert.Equal(expected: charges, actual: Get<PlayerVitals>().LightCharges);
    }

    [Fact]
    public void ProgressIsAsItWasWhenAltMWasPressedNotWhenTheWorldArrived()
    {
        LoadThreeBeaconWorld();
        var position = MovePlayerTo(new TileCoordinate(X: 8, Y: 8));
        var charges = Get<PlayerVitals>().LightCharges;
        PressAltM();

        // Play goes on while the world is fetched.
        MovePlayerTo(new TileCoordinate(X: 14, Y: 8));
        Get<LightBeacon>().Execute(Get<TileMap>().Beacons[1]);
        Get<WorldReloadState>().Archive = TestWorld.Zip(TestWorld.Files(beacons: [First, LitByPlayer]));

        Assert.True(Get<ApplyWorldReload>().Execute());

        Assert.Equal(expected: position, actual: PlayerPosition());
        Assert.False(Get<TileMap>().Beacons[1].Active);
        Assert.Equal(expected: charges, actual: Get<PlayerVitals>().LightCharges);
    }

    [Fact]
    public void WithNothingFetchedDoesNothing()
    {
        Assert.False(Get<ApplyWorldReload>().Execute());

        Assert.Null(Get<WorldReloadState>().Error);
    }
}
