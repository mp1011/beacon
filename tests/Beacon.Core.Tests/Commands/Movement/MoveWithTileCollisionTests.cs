using Beacon.Core.Commands.Level;
using Beacon.Core.Commands.Movement;
using Beacon.Core.Interfaces.Spatial;
using Beacon.Core.Models.Actors;
using Beacon.Core.Models.Level;

namespace Beacon.Core.Tests.Commands.Movement;

public class MoveWithTileCollisionTests
{
    private readonly TileMap _map = new();
    private readonly MoveWithTileCollision _command;

    public MoveWithTileCollisionTests() => _command = new MoveWithTileCollision(new FindSolidTiles(_map));

    private void Solid(int x, int y) => _map.Tiles[new TileCoordinate(x, y)] = TileType.Solid;

    [Fact]
    public void IntegratesVelocityInOpenSpaceKeepingTheFraction()
    {
        var player = new Player { Position = { X = 10, Y = 20 }, Velocity = { X = 600, Y = -300 }, Collision = { IsGrounded = true } };

        _command.Execute(player);

        Assert.Equal((12, (sbyte)90), (player.Position.X, player.Subpixel.X));
        Assert.Equal((19, (sbyte)-45), (player.Position.Y, player.Subpixel.Y));
        Assert.Equal((600, -300), (player.Velocity.X, player.Velocity.Y));
        Assert.False(player.Collision.IsGrounded);
    }

    // The tile at (3, 3) spans 48..64 on both axes; the player is 12x24.
    [Theory]
    [InlineData(35, 44, 510, 0, 36, 44)]   // moving right
    [InlineData(65, 44, -510, 0, 64, 44)]  // moving left
    [InlineData(50, 23, 0, 510, 50, 24)]   // moving down
    [InlineData(50, 65, 0, -510, 50, 64)]  // moving up
    public void StopsFlushAgainstASolidTileAndZeroesThatVelocityAndSubpixel(
        int x, int y, int velocityX, int velocityY, int expectedX, int expectedY)
    {
        Solid(3, 3);
        var player = new Player
        {
            Position = { X = x, Y = y },
            Subpixel = { X = (sbyte)Math.Sign(velocityX * 100), Y = (sbyte)Math.Sign(velocityY * 100) },
            Velocity = { X = velocityX, Y = velocityY },
        };

        _command.Execute(player);

        Assert.Equal((expectedX, expectedY), (player.Position.X, player.Position.Y));
        Assert.Equal(((sbyte)0, (sbyte)0), (player.Subpixel.X, player.Subpixel.Y));
        Assert.Equal((0, 0), (player.Velocity.X, player.Velocity.Y));
        Assert.Equal(velocityY > 0, player.Collision.IsGrounded);
    }

    [Theory]
    [InlineData(64, true)]    // too slow to change pixel, but resting on the floor
    [InlineData(0, true)]
    [InlineData(-64, false)]  // leaving the floor
    public void ABodyFlushOnAFloorIsGroundedUnlessMovingUp(int velocityY, bool grounded)
    {
        Solid(3, 3);
        var player = new Player { Position = { X = 50, Y = 24 }, Velocity = { Y = velocityY } };

        _command.Execute(player);

        Assert.Equal(24, player.Position.Y);
        Assert.Equal(grounded, player.Collision.IsGrounded);
        Assert.Equal(grounded ? 0 : velocityY, player.Velocity.Y);
        Assert.Equal(grounded ? 0 : velocityY, player.Subpixel.Y);
    }

    [Fact]
    public void ABodyOnePixelAboveAFloorIsNotGrounded()
    {
        Solid(3, 3);
        var player = new Player { Position = { X = 50, Y = 23 }, Velocity = { Y = 64 } };

        _command.Execute(player);

        Assert.False(player.Collision.IsGrounded);
        Assert.Equal(64, player.Velocity.Y);
    }

    [Fact]
    public void SlidingAlongAFloorIsNotBlockedAtTileSeams()
    {
        for (var x = 0; x < 6; x++)
        {
            Solid(x, 3);
        }

        var player = new Player { Position = { X = 2, Y = 24 } };

        for (var i = 0; i < 40; i++)
        {
            player.Velocity.X = Player.MoveSpeed;
            player.Velocity.Y = ApplyGravity.Gravity;
            _command.Execute(player);

            Assert.Equal(24, player.Position.Y);
            Assert.True(player.Collision.IsGrounded);
        }

        // 40 * 383 subpixels is 60 px and 20 over.
        Assert.Equal((62, (sbyte)20), (player.Position.X, player.Subpixel.X));
    }
}
