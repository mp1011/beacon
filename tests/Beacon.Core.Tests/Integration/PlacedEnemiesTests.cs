namespace Beacon.Core.Tests.Integration;

/// <summary>
/// Enemies saved in a world's region files, met by the player as the world streams: two regions side by side with a
/// floor, an orc in each and one across their border.
/// </summary>
public sealed class PlacedEnemiesTests : IDisposable
{
    private const int Border = 100;
    private const int StandingRow = 18;

    /// <summary>Far enough from the first orc that the camera has left it, with only the first region loaded.</summary>
    private const int DeepInHome = 80;

    /// <summary>Far enough past the border that the first region is unloaded.</summary>
    private const int DeepInAway = 170;

    private static readonly WorldRegion Home = TestWorlds.Region(name: "home", x: 0, y: 0, width: Border);
    private static readonly WorldRegion Away = TestWorlds.Region(name: "away", x: Border, y: 0, width: Border);
    private static readonly EnemySpawn HomeOrc = TestEnemyTypes.OrcAt(x: 10, y: StandingRow);
    private static readonly EnemySpawn AwayOrc = TestEnemyTypes.OrcAt(x: 130, y: StandingRow);

    /// <summary>On the first region's last tile, and wider than a tile, so it reaches into the second.</summary>
    private static readonly EnemySpawn BorderOrc = TestEnemyTypes.OrcAt(x: Border - 1, y: StandingRow);

    private readonly ServiceProvider _provider = new ServiceCollection().AddBeaconCore().BuildServiceProvider();

    public PlacedEnemiesTests()
    {
        TestEnemyTypes.Seed(_provider);
        Get<TileMap>().WithSheet();
        Get<WorldStreaming>().LoadDistance = 4;
        Get<WorldStreaming>().UnloadDistance = 9;
        StartWorld();
    }

    public void Dispose() => _provider.Dispose();

    private List<Orc> Orcs => Get<EnemyRoster>().Orcs;

    private T Get<T>() where T : notnull => _provider.GetRequiredService<T>();

    /// <summary>Parses and starts the world, as key 0 does.</summary>
    private void StartWorld()
    {
        var spawn = new TileCoordinate(X: 50, Y: StandingRow);
        Get<ParseWorld>().Execute(
            regions: [Home, Away],
            regionFiles: new Dictionary<string, byte[]>
            {
                [Home.Name] = TestWorlds.FileWithEnemies(Home, solid: Floor(Home), HomeOrc, BorderOrc),
                [Away.Name] = TestWorlds.FileWithEnemies(Away, solid: Floor(Away), AwayOrc),
            },
            beacons: [spawn]
        );
        var (lit, _, _, _) = Get<BakeLightCache>().Execute(beacons: [spawn], previous: []);
        Get<LoadLightCache>().Execute(Get<WriteLightCache>().Execute(lit));
        Get<StartLevel>().Execute();
    }

    private static HashSet<TileCoordinate> Floor(WorldRegion region) =>
    [
        .. Enumerable.Range(start: region.Bounds.X, count: region.Bounds.Width)
            .Select(x => new TileCoordinate(x, Y: StandingRow + 1)),
    ];

    /// <summary>Puts the player and the camera on a column and runs steps there.</summary>
    private void StepAt(int x, int count = 1)
    {
        for (var i = 0; i < count; i++)
        {
            new PlaceOnTile().Execute(body: Get<Player>(), tile: new TileCoordinate(x, Y: StandingRow));
            Get<CenterCameraOnPlayer>().Execute();
            Get<StepSimulation>().Execute();
        }
    }

    private static void AssertStandsOn(EnemySpawn spawn, Orc orc)
    {
        var placed = new Orc();
        new PlaceOnTile().Execute(body: placed, spawn.Tile);
        Assert.Equal(
            expected: (placed.Position.X, placed.Position.Y),
            actual: (orc.Position.X, orc.Position.Y)
        );
    }

    /// <summary>Lets every enemy come back from the dead, or none.</summary>
    private void AllowRespawn(bool allowed) => Get<DarkLevelBands>().Bands =
    [
        new(UpToDistance: null, StaminaLimit: 100, RespawnHpLimit: allowed ? int.MaxValue : 0),
    ];

    [Fact]
    public void TheWorldStartsWithOnlyTheLoadedRegionsEnemyOnItsTile() =>
        AssertStandsOn(spawn: HomeOrc, orc: Assert.Single(Orcs));

    [Fact]
    public void WalkingToTheOtherRegionSwapsTheEnemiesInPlay()
    {
        StepAt(x: Border - 3);
        Assert.Equal(expected: 3, actual: Orcs.Count);
        AssertStandsOn(spawn: AwayOrc, orc: Orcs.Single(orc => orc.CentreTile.X == AwayOrc.Tile.X));

        StepAt(DeepInAway);

        AssertStandsOn(spawn: AwayOrc, orc: Assert.Single(Orcs));
    }

    [Fact]
    public void AnEnemyComesBackHurtWhereItWas()
    {
        var orc = Assert.Single(Orcs);
        orc.Health--;
        orc.Position.X += 24;
        StepAt(DeepInHome);
        var before = (orc.Health, orc.Position.X, orc.Position.Y);

        StepAt(x: DeepInAway, count: 120);
        Assert.DoesNotContain(expected: orc, collection: Orcs);
        Assert.Equal(expected: before, actual: (orc.Health, orc.Position.X, orc.Position.Y));

        StepAt(DeepInHome);
        Assert.Contains(expected: orc, collection: Orcs);
        Assert.Equal(expected: before, actual: (orc.Health, orc.Position.X, orc.Position.Y));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ADeadEnemyComesBackDeadAndRespawnsOnlyWhereItsBandAllowsIt(bool allowed)
    {
        AllowRespawn(allowed: false);
        var orc = Assert.Single(Orcs);
        orc.Health = 0;
        StepAt(x: DeepInHome, count: 5);
        AllowRespawn(allowed);
        StepAt(x: DeepInAway, count: 5);
        Assert.DoesNotContain(expected: orc, collection: Orcs);
        Assert.Equal(expected: 0, actual: orc.Health);

        StepAt(x: DeepInHome, count: 5);

        Assert.Contains(expected: orc, collection: Orcs);
        Assert.Equal(expected: allowed ? orc.MaxHealth : 0, actual: orc.Health);
    }

    [Fact]
    public void ThePlayersDeathBringsBackOneFreshEnemyPerSpawn()
    {
        StepAt(DeepInAway);
        var before = Assert.Single(Orcs);
        before.Health--;
        Get<PlayerVitals>().Health = 0;

        Get<StepSimulation>().Execute();

        AssertStandsOn(spawn: HomeOrc, orc: Assert.Single(Orcs));
        StepAt(x: Border - 3);
        Assert.Equal(expected: 3, actual: Orcs.Count);
        Assert.DoesNotContain(expected: before, collection: Orcs);
        Assert.All(collection: Orcs, action: orc => Assert.Equal(expected: orc.MaxHealth, actual: orc.Health));
    }

    [Fact]
    public void LoadingTheWorldAgainLeavesNoEnemyOver()
    {
        StepAt(DeepInAway);

        StartWorld();

        AssertStandsOn(spawn: HomeOrc, orc: Assert.Single(Orcs));
        StepAt(x: Border - 3);
        Assert.Equal(expected: 3, actual: Orcs.Count);
    }

    [Fact]
    public void ATestLevelHasOnlyItsOwnEnemies()
    {
        Get<ParseLevelMap>().Execute("....\nP..N\n####");
        Get<StartLevel>().Execute();

        Get<StepSimulation>().Execute();

        Assert.Equal(expected: 3, actual: Assert.Single(Orcs).CentreTile.X);
        Assert.Empty(Get<EnemiesSetAside>().Orcs);
    }
}
