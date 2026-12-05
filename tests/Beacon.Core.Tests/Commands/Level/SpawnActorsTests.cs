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

        Assert.Equal((3 * 16 + 2, 6 * 16 - 24), (player.BoxLeft, player.BoxTop));
        Assert.Equal((7 * 16 + 2, 3 * 16 - 24), (npc.BoxLeft, npc.BoxTop));
    }

    [Fact]
    public void ForgetsTheJumpAllowancesCarriedFromBefore()
    {
        var player = new Player { CoyoteStepsLeft = 3, JumpBufferStepsLeft = 3 };

        new SpawnActors(new TileMap(), player, new DummyTestNPC(), new PlaceOnTile()).Execute();

        Assert.Equal((0, 0), (player.CoyoteStepsLeft, player.JumpBufferStepsLeft));
    }

    [Fact]
    public void RestartsTheNpcJumpTimer()
    {
        var npc = new DummyTestNPC { StepsUntilJump = 1 };

        new SpawnActors(new TileMap(), new Player(), npc, new PlaceOnTile()).Execute();

        Assert.Equal(DummyTestNPC.JumpIntervalSteps, npc.StepsUntilJump);
    }
}
