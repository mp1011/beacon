namespace Beacon.Core.Tests.Integration;

/// <summary>A saved world streamed by the real services, at launch, on a step and on a restart.</summary>
public sealed class StreamWorldTests : IDisposable
{
    private static readonly WorldRegion Home = TestWorlds.Region(name: "home", x: 0, y: 0);
    private static readonly WorldRegion Away = TestWorlds.Region(name: "away", x: 20, y: 0);
    private static readonly TileCoordinate Spawn = new(X: 5, Y: 18);

    /// <summary>A tile of <see cref="Away"/>, which starts 15 tiles from the spawn.</summary>
    private static readonly TileCoordinate InAway = new(X: 30, Y: 5);

    private readonly ServiceProvider _provider = new ServiceCollection().AddBeaconCore().BuildServiceProvider();

    public StreamWorldTests()
    {
        TestEnemyTypes.Seed(_provider);
        Get<TileMap>().WithSheet();
        Get<WorldStreaming>().LoadDistance = 4;
        Get<WorldStreaming>().UnloadDistance = 9;
        Get<ParseWorld>().Execute(
            regions: [Home, Away],
            regionFiles: new Dictionary<string, byte[]>
            {
                [Home.Name] = TestWorlds.File(Home),
                [Away.Name] = TestWorlds.File(Away),
            },
            beacons: [Spawn]
        );
        var (lit, _, _, _) = Get<BakeLightCache>().Execute(beacons: [Spawn], previous: []);
        Get<LoadLightCache>().Execute(Get<WriteLightCache>().Execute(lit));
        Get<StartLevel>().Execute();
    }

    public void Dispose() => _provider.Dispose();

    private T Get<T>() where T : notnull => _provider.GetRequiredService<T>();

    private TileType AwayTile() => Get<FindTileType>().Execute(InAway);

    private void StepAt(int x)
    {
        new PlaceOnTile().Execute(body: Get<Player>(), tile: Spawn with { X = x });
        Get<StepSimulation>().Execute();
    }

    [Fact]
    public void LaunchesWithOnlyTheRegionsNearTheSpawn()
    {
        Assert.Equal(expected: TileType.Empty, actual: Get<FindTileType>().Execute(Spawn));
        Assert.Equal(expected: TileType.Solid, actual: AwayTile());
    }

    [Fact]
    public void AStepLoadsTheRegionThePlayerNears()
    {
        StepAt(x: 6);
        Assert.Equal(expected: TileType.Solid, actual: AwayTile());

        StepAt(x: 17);

        Assert.Equal(expected: TileType.Empty, actual: AwayTile());
    }

    [Fact]
    public void LoadingAndUnloadingRegionsLeavesTheLightAsItWas()
    {
        var windows = Get<LightMap>().Windows;
        var lengths = windows.Select(window => window.PathLengths.ToArray()).ToList();

        StepAt(x: 17);
        StepAt(x: 35);

        Assert.Same(expected: windows, actual: Get<LightMap>().Windows);
        Assert.Equal(expected: lengths, actual: windows.Select(window => window.PathLengths));
    }

    [Fact]
    public void ABeaconLightsARegionThatIsNotLoaded()
    {
        Assert.Equal(expected: TileType.Solid, actual: AwayTile());

        Assert.True(float.IsFinite(Get<LightMap>().PathLengthAt(Spawn with { X = 22 })));
    }

    [Fact]
    public void ARestartUnloadsWhatIsFarFromTheSpawn()
    {
        StepAt(x: 17);

        Get<StartLevel>().Execute();

        Assert.Equal(expected: TileType.Solid, actual: AwayTile());
    }

    [Fact]
    public void ARestartLoadsTheSpawnRegionAgain()
    {
        StepAt(x: 35);
        Assert.Equal(expected: TileType.Solid, actual: Get<FindTileType>().Execute(Spawn));

        Get<StartLevel>().Execute();

        Assert.Equal(expected: TileType.Empty, actual: Get<FindTileType>().Execute(Spawn));
    }
}
