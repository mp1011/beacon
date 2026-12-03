using Beacon.Core.Commands.Level;
using Beacon.Core.Commands.Movement;
using Beacon.Core.Models.Actors;
using Beacon.Core.Models.Level;
using Beacon.Core.Models.Time;

namespace Beacon.Core.Tests.Commands.Movement;

public class MoveWithTileCollisionTests
{
    private const float Dt = (float)FixedStepAccumulator.StepSeconds;

    private readonly TileMap _map = new();
    private readonly MoveWithTileCollision _command;

    public MoveWithTileCollisionTests() => _command = new MoveWithTileCollision(new FindSolidTiles(_map));

    private void Solid(int x, int y) => _map.Tiles[new TileCoordinate(x, y)] = TileType.Solid;

    [Fact]
    public void IntegratesVelocityInOpenSpace()
    {
        var player = new Player { X = 10f, Y = 20f, VelocityX = 120f, VelocityY = -60f, IsGrounded = true };

        _command.Execute(player);

        Assert.Equal(10f + 120f * Dt, player.X, 4);
        Assert.Equal(20f - 60f * Dt, player.Y, 4);
        Assert.False(player.IsGrounded);
    }

    // The tile at (3, 3) spans 48..64 on both axes; the player is 12x24.
    [Theory]
    [InlineData(35f, 44f, 120f, 0f, 36f, 44f)]   // moving right
    [InlineData(65f, 44f, -120f, 0f, 64f, 44f)]  // moving left
    [InlineData(50f, 23f, 0f, 120f, 50f, 24f)]   // moving down
    [InlineData(50f, 65f, 0f, -120f, 50f, 64f)]  // moving up
    public void StopsFlushAgainstASolidTileAndZeroesThatVelocity(
        float x, float y, float velocityX, float velocityY, float expectedX, float expectedY)
    {
        Solid(3, 3);
        var player = new Player { X = x, Y = y, VelocityX = velocityX, VelocityY = velocityY };

        _command.Execute(player);

        Assert.Equal(expectedX, player.X);
        Assert.Equal(expectedY, player.Y);
        Assert.Equal(0f, player.VelocityX);
        Assert.Equal(0f, player.VelocityY);
        Assert.Equal(velocityY > 0f, player.IsGrounded);
    }

    [Fact]
    public void SlidingAlongAFloorIsNotBlockedAtTileSeams()
    {
        for (var x = 0; x < 6; x++)
        {
            Solid(x, 3);
        }

        var player = new Player { X = 2f, Y = 24f };

        for (var i = 0; i < 40; i++)
        {
            player.VelocityX = Player.MoveSpeed;
            player.VelocityY = 15f;
            _command.Execute(player);

            Assert.Equal(24f, player.Y);
            Assert.True(player.IsGrounded);
        }

        Assert.Equal(2f + 40 * Player.MoveSpeed * Dt, player.X, 3);
    }
}
