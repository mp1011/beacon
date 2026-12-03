using Beacon.Core.Commands.Level;
using Beacon.Core.Commands.Movement;
using Beacon.Core.Models.Actors;
using Beacon.Core.Models.Level;

namespace Beacon.Core.Tests.Commands.Movement;

public class MovePlayerTests
{
    private const int FloorTop = 10 * TileMap.TileSize;

    private readonly TileMap _map = new();
    private readonly Player _player = new() { X = 40 };
    private readonly MovePlayer _command;

    public MovePlayerTests()
    {
        _map.Tiles[new TileCoordinate(2, 10)] = TileType.Solid;
        _map.Tiles[new TileCoordinate(3, 10)] = TileType.Solid;
        _command = new MovePlayer(_player, new ApplyGravity(), new MoveWithTileCollision(new FindSolidTiles(_map)));
    }

    [Fact]
    public void AppliesGravityBeforeMovingThroughOpenAir()
    {
        _player.Y = 20;

        _command.Execute();

        Assert.Equal(ApplyGravity.Gravity, _player.VelocityY);
        Assert.Equal(ApplyGravity.Gravity, _player.SubpixelY);
        Assert.False(_player.IsGrounded);
    }

    [Fact]
    public void APlayerRestingOnTheFloorStaysGroundedWithoutSinking()
    {
        _player.Y = FloorTop - _player.Height;

        _command.Execute();

        Assert.Equal(FloorTop, _player.Y + _player.Height);
        Assert.True(_player.IsGrounded);
        Assert.Equal(0, _player.VelocityY);
    }
}
