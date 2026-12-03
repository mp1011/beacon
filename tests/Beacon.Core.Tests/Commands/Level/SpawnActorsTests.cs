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

    [Fact]
    public void RestartsTheNpcJumpTimer()
    {
        var npc = new DummyTestNPC { StepsUntilJump = 1 };

        new SpawnActors(new TileMap(), new Player(), npc, new PlaceOnTile()).Execute();

        Assert.Equal(DummyTestNPC.JumpIntervalSteps, npc.StepsUntilJump);
    }
}
