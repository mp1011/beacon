namespace Beacon.Core.Tests.Commands.Level;

public class SpawnActorsTests
{
    [Fact]
    public void PlacesEachActorOnItsOwnSpawnTile()
    {
        var map = new TileMap { Spawn = new TileCoordinate(X: 3, Y: 5), NpcSpawn = new TileCoordinate(X: 7, Y: 2) };
        var player = new Player();
        var orc = new Orc();

        new SpawnActors(tileMap: map, player, orc, new PlaceOnTile()).Execute();

        Assert.Equal(expected: (3 * 16 + 2, 6 * 16 - 24), actual: (player.BoxLeft, player.BoxTop));
        Assert.Equal(expected: (7 * 16 - 2, 3 * 16 - 38), actual: (orc.BoxLeft, orc.BoxTop));
        Assert.Equal(expected: (7 * 16 + 8, 3 * 16), actual: (orc.Position.X, orc.Position.Y));
    }

    [Fact]
    public void ForgetsTheJumpAllowancesCarriedFromBefore()
    {
        var player = new Player { CoyoteStepsLeft = 3, JumpBufferStepsLeft = 3 };

        new SpawnActors(new TileMap(), player, new Orc(), new PlaceOnTile()).Execute();

        Assert.Equal(expected: (0, 0), actual: (player.CoyoteStepsLeft, player.JumpBufferStepsLeft));
    }

    [Fact]
    public void RefillsTheOrcsStamina()
    {
        var orc = new Orc { MaxStamina = 55, Stamina = 0, StaminaRecoveryProgress = 7 };

        new SpawnActors(new TileMap(), new Player(), orc, new PlaceOnTile()).Execute();

        Assert.Equal(expected: (55, 0), actual: (orc.Stamina, orc.StaminaRecoveryProgress));
    }

    [Fact]
    public void LeavesTheDummyNpcAtItsDefault()
    {
        var dummy = new DummyTestNPC();
        var map = new TileMap { NpcSpawn = new TileCoordinate(X: 7, Y: 2) };

        new SpawnActors(tileMap: map, new Player(), new Orc(), new PlaceOnTile()).Execute();

        Assert.Equal(expected: (0, 0), actual: (dummy.Position.X, dummy.Position.Y));
    }
}
