namespace Beacon.Core.Tests.Commands.Movement;

public class MoveBodyTests
{
    private const int FloorTop = 10 * TileMap.TileSize;

    private readonly TileMap _map = TestTileMaps.Open();
    private readonly Player _player = new() { BoxLeft = 40 };
    private readonly MoveBody _command;

    public MoveBodyTests()
    {
        _map.SetSolid(x: 2, y: 10);
        _map.SetSolid(x: 3, y: 10);
        _command = new MoveBody(
            new ApplyGravity(),
            new MoveWithTileCollision(new FindSolidTiles(new FindTileType(_map)))
        );
    }

    [Fact]
    public void AppliesGravityBeforeMovingThroughOpenAir()
    {
        _player.BoxTop = 20;

        _command.Execute(_player);

        Assert.Equal(expected: ApplyGravity.Gravity, actual: _player.Velocity.Y);
        Assert.Equal(expected: ApplyGravity.Gravity, actual: _player.Subpixel.Y);
        Assert.False(_player.Collision.IsGrounded);
    }

    [Fact]
    public void ABodyRestingOnTheFloorStaysGroundedWithoutSinking()
    {
        _player.BoxTop = FloorTop - _player.Height;

        _command.Execute(_player);

        Assert.Equal(expected: FloorTop, actual: _player.BoxBottom);
        Assert.True(_player.Collision.IsGrounded);
        Assert.Equal(expected: 0, actual: _player.Velocity.Y);
    }
}
