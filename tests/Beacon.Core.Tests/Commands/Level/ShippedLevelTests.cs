namespace Beacon.Core.Tests.Commands.Level;

/// <summary>Loads the map files that Beacon.Web embeds (linked into the test output).</summary>
public class ShippedLevelTests
{
    [Fact]
    public void TheShippedMapIsWideAndTheActorsComeToRestOnItsGround()
    {
        using var provider = new ServiceCollection().AddBeaconCore().BuildServiceProvider();
        provider.GetRequiredService<ParseLevelMap>()
            .Execute(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "level01.txt")));
        provider.GetRequiredService<SpawnActors>().Execute();
        var map = provider.GetRequiredService<TileMap>();
        var player = provider.GetRequiredService<Player>();
        var spawnY = player.Position.Y;
        var npc = provider.GetRequiredService<DummyTestNPC>();
        var npcSpawn = (npc.Position.X, npc.Position.Y);

        Step(provider, 60);

        Assert.True(map.Regions.Max(r => r.Origin.X + r.Width) - map.Regions.Min(r => r.Origin.X) >= 60);
        Assert.True(player.Collision.IsGrounded);
        Assert.Equal(spawnY, player.Position.Y);
        Assert.NotEqual(map.Spawn, map.NpcSpawn);
        Assert.True(npc.Collision.IsGrounded);
        Assert.Equal(npcSpawn.Y, npc.Position.Y);
        Assert.True(npc.Position.X < npcSpawn.X); // it has started toward the player
    }

    [Fact]
    public void TheShippedBitmapMapStartsBothActorsOnSolidGround()
    {
        using var provider = new ServiceCollection().AddBeaconCore().BuildServiceProvider();
        provider.GetRequiredService<ParseBitmapLevelMap>()
            .Execute(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, "level02.bmp")));
        provider.GetRequiredService<SpawnActors>().Execute();
        var player = provider.GetRequiredService<Player>();
        var npc = provider.GetRequiredService<DummyTestNPC>();
        var spawnY = (Player: player.Position.Y, Npc: npc.Position.Y);

        Step(provider, 1);

        Assert.True(player.Collision.IsGrounded);
        Assert.True(npc.Collision.IsGrounded);
        Assert.Equal(spawnY, (player.Position.Y, npc.Position.Y));

        // The NPC walks off a ledge toward the player, so after a second only the player is still at spawn height.
        Step(provider, 59);

        Assert.Equal(spawnY.Player, player.Position.Y);
        Assert.True(npc.Collision.IsGrounded);
    }

    [Theory]
    [InlineData("level01.txt")]
    [InlineData("level02.bmp")]
    public void EachShippedMapHasALitBeaconOnAnEmptyTileNearThePlayerSpawn(string file)
    {
        using var provider = new ServiceCollection().AddBeaconCore().BuildServiceProvider();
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

        Assert.Equal(TileType.Empty, provider.GetRequiredService<FindTileType>().Execute(map.BeaconTile));
        Assert.True(Math.Abs(map.BeaconTile.X - map.Spawn.X) <= 10 && Math.Abs(map.BeaconTile.Y - map.Spawn.Y) <= 10);
        Assert.Equal(1f, brightness.Execute(map.BeaconTile));
        Assert.True(brightness.Execute(map.Spawn) > 0.9f);
    }

    private static void Step(IServiceProvider provider, int steps)
    {
        for (var i = 0; i < steps; i++)
        {
            provider.GetRequiredService<StepSimulation>().Execute();
        }
    }
}
