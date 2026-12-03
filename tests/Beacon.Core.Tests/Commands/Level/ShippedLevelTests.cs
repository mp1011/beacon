using Beacon.Core.Composition;
using Beacon.Core.Commands.Level;
using Beacon.Core.Commands.Simulation;
using Beacon.Core.Models.Actors;
using Beacon.Core.Models.Level;
using Microsoft.Extensions.DependencyInjection;

namespace Beacon.Core.Tests.Commands.Level;

/// <summary>Loads the map file that Beacon.Web embeds (linked into the test output).</summary>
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

        for (var i = 0; i < 60; i++)
        {
            provider.GetRequiredService<StepSimulation>().Execute();
        }

        Assert.True(map.Tiles.Keys.Max(c => c.X) - map.Tiles.Keys.Min(c => c.X) + 1 >= 60);
        Assert.True(player.Collision.IsGrounded);
        Assert.Equal(spawnY, player.Position.Y);
        Assert.NotEqual(map.Spawn, map.NpcSpawn);
        Assert.True(npc.Collision.IsGrounded);
        Assert.Equal(npcSpawn.Y, npc.Position.Y);
        Assert.True(npc.Position.X < npcSpawn.X); // it has started toward the player
    }
}
