namespace Beacon.Core.Tests.Commands.Level;

public class SpawnActorsTests
{
    [Fact]
    public void PlacesEachActorOnItsOwnSpawnTile()
    {
        var map = new TileMap { Spawn = new TileCoordinate(3, 5), NpcSpawn = new TileCoordinate(7, 2) };
        var player = new Player();
        var orc = new Orc();

        new SpawnActors(map, player, orc, new PlaceOnTile()).Execute();

        Assert.Equal((3 * 16 + 2, 6 * 16 - 24), (player.BoxLeft, player.BoxTop));
        Assert.Equal((7 * 16 - 2, 3 * 16 - 38), (orc.BoxLeft, orc.BoxTop));
        Assert.Equal((7 * 16 + 8, 3 * 16), (orc.Position.X, orc.Position.Y));
    }

    [Fact]
    public void ForgetsTheJumpAllowancesCarriedFromBefore()
    {
        var player = new Player { CoyoteStepsLeft = 3, JumpBufferStepsLeft = 3 };

        new SpawnActors(new TileMap(), player, new Orc(), new PlaceOnTile()).Execute();

        Assert.Equal((0, 0), (player.CoyoteStepsLeft, player.JumpBufferStepsLeft));
    }

    [Fact]
    public void LeavesTheDummyNpcAtItsDefault()
    {
        var dummy = new DummyTestNPC();
        var map = new TileMap { NpcSpawn = new TileCoordinate(7, 2) };

        new SpawnActors(map, new Player(), new Orc(), new PlaceOnTile()).Execute();

        Assert.Equal((0, 0), (dummy.Position.X, dummy.Position.Y));
    }
}
