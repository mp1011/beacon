namespace Beacon.Core.Tests.Commands.Level;

public class SpawnActorsTests
{
    [Fact]
    public void PlacesEachActorOnItsOwnSpawnTile()
    {
        var map = new TileMap { Spawn = new TileCoordinate(X: 3, Y: 5), NpcSpawn = new TileCoordinate(X: 7, Y: 2) };
        var player = new Player();
        var orc = new Orc();

        new SpawnActors(tileMap: map, player, orc, new JawBat(), new PlaceOnTile()).Execute();

        Assert.Equal(expected: (3 * 16 + 2, 6 * 16 - 24), actual: (player.BoxLeft, player.BoxTop));
        Assert.Equal(expected: (7 * 16 - 2, 3 * 16 - 38), actual: (orc.BoxLeft, orc.BoxTop));
        Assert.Equal(expected: (7 * 16 + 8, 3 * 16), actual: (orc.Position.X, orc.Position.Y));
    }

    [Fact]
    public void PlacesTheJawBatOnItsSpawnTileAtRest()
    {
        var map = new TileMap { JawBatSpawn = new TileCoordinate(X: 4, Y: 6) };
        var jawBat = new JawBat { Motion = { Velocity = { X = 30, Y = 40 } } };

        new SpawnActors(tileMap: map, new Player(), new Orc(), jawBat, new PlaceOnTile()).Execute();

        Assert.Equal(expected: (4 * 16 + 2, 7 * 16 - 12), actual: (jawBat.BoxLeft, jawBat.BoxTop));
        Assert.Equal(expected: (0, 0), actual: (jawBat.Velocity.X, jawBat.Velocity.Y));
    }

    [Fact]
    public void MakesTheJawBatsSpawnPlaceItsHome()
    {
        var map = new TileMap { JawBatSpawn = new TileCoordinate(X: 4, Y: 6) };
        var jawBat = new JawBat();

        new SpawnActors(tileMap: map, new Player(), new Orc(), jawBat, new PlaceOnTile()).Execute();

        var here = new PixelPoint(X: jawBat.Position.X, Y: jawBat.Position.Y);
        Assert.Equal(expected: (here, here), actual: (jawBat.HomePosition, jawBat.TargetPosition));
    }

    [Fact]
    public void ForgetsTheJumpAllowancesCarriedFromBefore()
    {
        var player = new Player { CoyoteStepsLeft = 3, JumpBufferStepsLeft = 3 };

        new SpawnActors(new TileMap(), player, new Orc(), new JawBat(), new PlaceOnTile()).Execute();

        Assert.Equal(expected: (0, 0), actual: (player.CoyoteStepsLeft, player.JumpBufferStepsLeft));
    }

    [Fact]
    public void RefillsTheOrcsStamina()
    {
        var orc = new Orc { MaxStamina = 55, Stamina = 0, StaminaRecoveryProgress = 7 };

        new SpawnActors(new TileMap(), new Player(), orc, new JawBat(), new PlaceOnTile()).Execute();

        Assert.Equal(expected: (55, 0), actual: (orc.Stamina, orc.StaminaRecoveryProgress));
    }

    [Fact]
    public void LeavesTheDummyNpcAtItsDefault()
    {
        var dummy = new DummyTestNPC();
        var map = new TileMap { NpcSpawn = new TileCoordinate(X: 7, Y: 2) };

        new SpawnActors(tileMap: map, new Player(), new Orc(), new JawBat(), new PlaceOnTile()).Execute();

        Assert.Equal(expected: (0, 0), actual: (dummy.Position.X, dummy.Position.Y));
    }
}
