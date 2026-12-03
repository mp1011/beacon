using Beacon.Core.Commands.Level;
using Beacon.Core.Commands.Movement;
using Beacon.Core.Interfaces.Spatial;
using Beacon.Core.Models.Actors;
using Beacon.Core.Models.Level;

namespace Beacon.Core.Tests.Commands.Movement;

public class MoveBodyTests
{
    private const int FloorTop = 10 * TileMap.TileSize;

    private readonly TileMap _map = new();
    private readonly Player _player = new() { Position = { X = 40 } };
    private readonly MoveBody _command;

    public MoveBodyTests()
    {
        _map.Tiles[new TileCoordinate(2, 10)] = TileType.Solid;
        _map.Tiles[new TileCoordinate(3, 10)] = TileType.Solid;
        _command = new MoveBody(new ApplyGravity(), new MoveWithTileCollision(new FindSolidTiles(_map)));
    }

    [Fact]
    public void AppliesGravityBeforeMovingThroughOpenAir()
    {
        _player.Position.Y = 20;

        _command.Execute(_player);

        Assert.Equal(ApplyGravity.Gravity, _player.Velocity.Y);
        Assert.Equal(ApplyGravity.Gravity, _player.Subpixel.Y);
        Assert.False(_player.Collision.IsGrounded);
    }

    [Fact]
    public void ABodyRestingOnTheFloorStaysGroundedWithoutSinking()
    {
        _player.Position.Y = FloorTop - _player.Height;

        _command.Execute(_player);

        Assert.Equal(FloorTop, _player.Position.Y + _player.Height);
        Assert.True(_player.Collision.IsGrounded);
        Assert.Equal(0, _player.Velocity.Y);
    }
}
