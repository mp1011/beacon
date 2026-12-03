using Beacon.Core.Commands.Level;
using Beacon.Core.Models.Actors;
using Beacon.Core.Models.Level;

namespace Beacon.Core.Tests.Commands.Level;

public class SpawnActorsTests
{
    [Fact]
    public void PlacesEachActorOnItsOwnSpawnTile()
    {
        var map = new TileMap { Spawn = new TileCoordinate(3, 5), NpcSpawn = new TileCoordinate(7, 2) };
        var player = new Player();
        var npc = new DummyTestNPC();

        new SpawnActors(map, player, npc, new PlaceOnTile()).Execute();

        Assert.Equal((3 * 16 + 2, 6 * 16 - 24), (player.Position.X, player.Position.Y));
        Assert.Equal((7 * 16 + 2, 3 * 16 - 24), (npc.Position.X, npc.Position.Y));
    }
}
