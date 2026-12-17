namespace Beacon.Core.Tests.Integration;

/// <summary>Loads the map files that Beacon.Web embeds (linked into the test output).</summary>
public class ShippedLevelTests
{
    /// <summary>Core services with the shipped tile sheet loaded, as the web host does before parsing a level.</summary>
    private static ServiceProvider ShippedProvider()
    {
        var provider = new ServiceCollection().AddBeaconCore().BuildServiceProvider();
        TestEnemyTypes.Seed(provider, json: File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "enemies.json")));
        provider.GetRequiredService<ParseTileSheet>().Execute(
            name: TileSheet.DefaultName,
            image: "tiles.pixels.png",
            json: File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "tiles.pixels.json"))
        );
        return provider;
    }

    [Fact]
    public void TheShippedMapIsWideAndTheActorsComeToRestOnItsGround()
    {
        using var provider = ShippedProvider();
        provider.GetRequiredService<ParseLevelMap>()
            .Execute(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "level01.txt")));
        provider.GetRequiredService<SpawnActors>().Execute();
        var map = provider.GetRequiredService<TileMap>();
        var player = provider.GetRequiredService<Player>();
        var spawnY = player.BoxTop;
        var npc = provider.GetRequiredService<EnemyRoster>().Orcs[0];
        var npcSpawn = (X: npc.BoxLeft, Y: npc.BoxTop);

        Step(provider, steps: 60);

        Assert.True(map.Regions.Max(r => r.Origin.X + r.Width) - map.Regions.Min(r => r.Origin.X) >= 60);
        Assert.True(player.Collision.IsGrounded);
        Assert.Equal(expected: spawnY, actual: player.BoxTop);
        Assert.NotEqual(expected: map.Spawn, actual: map.TilesOf(TestEnemyTypes.Orc)[0]);
        Assert.True(npc.Collision.IsGrounded);
        Assert.Equal(expected: npcSpawn.Y, actual: npc.BoxTop);
    }

    [Fact]
    public void TheShippedBitmapMapStartsBothActorsOnSolidGround()
    {
        using var provider = ShippedProvider();
        provider.GetRequiredService<ParseBitmapLevelMap>()
            .Execute(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, "level02.bmp")));
        provider.GetRequiredService<SpawnActors>().Execute();
        var player = provider.GetRequiredService<Player>();
        var npc = provider.GetRequiredService<EnemyRoster>().Orcs[0];
        var spawnY = (Player: player.BoxTop, Npc: npc.BoxTop);

        Step(provider, steps: 1);

        Assert.True(player.Collision.IsGrounded);
        Assert.True(npc.Collision.IsGrounded);
        Assert.Equal(expected: spawnY, actual: (player.BoxTop, npc.BoxTop));

        Step(provider, steps: 59);

        Assert.Equal(expected: spawnY, actual: (player.BoxTop, npc.BoxTop));
        Assert.True(npc.Collision.IsGrounded);
    }

    [Theory]
    [InlineData("level01.txt")]
    [InlineData("level02.bmp")]
    [InlineData("level03.txt")]
    public void EachShippedMapHasALitBeaconOnAnEmptyTileNearThePlayerSpawn(string file)
    {
        using var provider = ShippedProvider();
        var path = Path.Combine(AppContext.BaseDirectory, file);
        if (file.EndsWith(".bmp"))
        {
            provider.GetRequiredService<ParseBitmapLevelMap>().Execute(File.ReadAllBytes(path));
        }
        else
        {
            provider.GetRequiredService<ParseLevelMap>().Execute(File.ReadAllText(path));
        }

        provider.GetRequiredService<StartLevel>().Execute();
        var map = provider.GetRequiredService<TileMap>();
        var brightness = provider.GetRequiredService<MeasureTileBrightness>();

        var beacon = map.Beacons.First(b => b.Active).Tile;
        Assert.Equal(
            expected: TileType.Empty,
            actual: provider.GetRequiredService<FindTileType>().Execute(beacon)
        );
        Assert.True(Math.Abs(beacon.X - map.Spawn.X) <= 10 && Math.Abs(beacon.Y - map.Spawn.Y) <= 10);
        Assert.Equal(expected: 1f, actual: brightness.Execute(beacon));
        Assert.True(brightness.Execute(map.Spawn) > 0.9f);
    }

    [Fact]
    public void TheLightTestMapIsAFlatHallwayLeadingFromTheBeaconAtTheLeftIntoTheDark()
    {
        using var provider = ShippedProvider();
        provider.GetRequiredService<ParseLevelMap>()
            .Execute(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "level03.txt")));
        provider.GetRequiredService<StartLevel>().Execute();
        var map = provider.GetRequiredService<TileMap>();
        var tileType = provider.GetRequiredService<FindTileType>();
        var brightness = provider.GetRequiredService<MeasureTileBrightness>();
        var screenTiles = Camera.ViewWidth / TileMap.TileSize;
        var first = map.Beacons.First(b => b.Active).Tile;
        var darkX = first.X + LightMap.FalloffRadius;

        Assert.All(
            collection: [first, map.Spawn, map.TilesOf(TestEnemyTypes.Orc)[0]],
            action: tile => Assert.InRange(actual: tile.X, low: 1, high: screenTiles)
        );
        Assert.Equal(expected: map.Spawn.Y, actual: map.TilesOf(TestEnemyTypes.Orc)[0].Y);
        for (var x = map.Spawn.X; x <= darkX; x++)
        {
            Assert.Equal(expected: TileType.Empty, actual: tileType.Execute(new TileCoordinate(X: x, Y: map.Spawn.Y)));
            var floor = new TileCoordinate(X: x, Y: map.Spawn.Y + 1);
            Assert.Equal(expected: TileType.Solid, actual: tileType.Execute(floor));
        }

        var halfway = new TileCoordinate(X: first.X + LightMap.FalloffRadius / 2, Y: map.Spawn.Y);
        Assert.InRange(actual: brightness.Execute(halfway), low: 0.25f, high: 0.75f);
        Assert.InRange(
            actual: brightness.Execute(new TileCoordinate(X: darkX, Y: map.Spawn.Y)),
            low: 0f,
            high: 0.1f
        );
    }

    [Fact]
    public void TheLightTestMapHasASecondUnlitBeaconDownTheHallwayThatIsDimButNotDark()
    {
        using var provider = ShippedProvider();
        provider.GetRequiredService<ParseLevelMap>()
            .Execute(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "level03.txt")));
        provider.GetRequiredService<StartLevel>().Execute();
        var map = provider.GetRequiredService<TileMap>();
        var brightness = provider.GetRequiredService<MeasureTileBrightness>();

        var lit = map.Beacons.Single(b => b.Active).Tile;
        var unlit = map.Beacons.Single(b => !b.Active).Tile;

        Assert.True(unlit.X > lit.X);
        Assert.Equal(expected: TileType.Empty, actual: provider.GetRequiredService<FindTileType>().Execute(unlit));
        Assert.InRange(actual: brightness.Execute(unlit), low: 0.05f, high: 0.6f);
    }

    private static void Step(IServiceProvider provider, int steps)
    {
        for (var i = 0; i < steps; i++)
        {
            provider.GetRequiredService<StepSimulation>().Execute();
        }
    }
}
