namespace Beacon.Core.Tests.Commands.Movement;

public class MoveBodyTests
{
    private const int FloorTop = 10 * TileMap.TileSize;

    private readonly TileMap _map = TestTileMaps.Open();
    private readonly Player _player = new() { BoxLeft = 40 };
    private readonly MoveBody _command;

    public MoveBodyTests()
    {
        _map.SetSolid(2, 10);
        _map.SetSolid(3, 10);
        _command = new MoveBody(new ApplyGravity(), new MoveWithTileCollision(new FindSolidTiles(new FindTileType(_map))));
    }

    [Fact]
    public void AppliesGravityBeforeMovingThroughOpenAir()
    {
        _player.BoxTop = 20;

        _command.Execute(_player);

        Assert.Equal(ApplyGravity.Gravity, _player.Velocity.Y);
        Assert.Equal(ApplyGravity.Gravity, _player.Subpixel.Y);
        Assert.False(_player.Collision.IsGrounded);
    }

    [Fact]
    public void ABodyRestingOnTheFloorStaysGroundedWithoutSinking()
    {
        _player.BoxTop = FloorTop - _player.Height;

        _command.Execute(_player);

        Assert.Equal(FloorTop, _player.BoxBottom);
        Assert.True(_player.Collision.IsGrounded);
        Assert.Equal(0, _player.Velocity.Y);
    }
}
