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
        var spawnY = player.Y;
        var npc = provider.GetRequiredService<DummyTestNPC>();
        var npcSpawn = (npc.X, npc.Y);

        for (var i = 0; i < 60; i++)
        {
            provider.GetRequiredService<StepSimulation>().Execute();
        }

        Assert.True(map.Tiles.Keys.Max(c => c.X) - map.Tiles.Keys.Min(c => c.X) + 1 >= 60);
        Assert.True(player.IsGrounded);
        Assert.Equal(spawnY, player.Y);
        Assert.NotEqual(map.Spawn, map.NpcSpawn);
        Assert.True(npc.IsGrounded);
        Assert.Equal(npcSpawn.Y, npc.Y);
        Assert.True(npc.X < npcSpawn.X); // it has started toward the player
    }
}
