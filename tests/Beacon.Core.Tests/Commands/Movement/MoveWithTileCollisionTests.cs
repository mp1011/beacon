namespace Beacon.Core.Tests.Commands.Movement;

public class MoveWithTileCollisionTests
{
    private readonly TileMap _map = TestTileMaps.Open();
    private readonly MoveWithTileCollision _command;

    public MoveWithTileCollisionTests() => _command = new MoveWithTileCollision(new FindSolidTiles(_map.TypeFinder()));

    private void Solid(int x, int y) => _map.SetSolid(x, y);

    [Fact]
    public void IntegratesVelocityInOpenSpaceKeepingTheFraction()
    {
        var player = new Player { BoxLeft = 10, BoxTop = 20, Velocity = { X = 600, Y = -300 }, Collision = { IsGrounded = true } };

        _command.Execute(player);

        Assert.Equal(expected: (12, (sbyte)90), actual: (player.BoxLeft, player.Subpixel.X));
        Assert.Equal(expected: (19, (sbyte)-45), actual: (player.BoxTop, player.Subpixel.Y));
        Assert.Equal(expected: (600, -300), actual: (player.Velocity.X, player.Velocity.Y));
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
        Solid(x: 3, y: 3);
        var player = new Player
        {
            BoxLeft = x, BoxTop = y,
            Subpixel = { X = (sbyte)Math.Sign(velocityX * 100), Y = (sbyte)Math.Sign(velocityY * 100) },
            Velocity = { X = velocityX, Y = velocityY },
        };

        _command.Execute(player);

        Assert.Equal(expected: (expectedX, expectedY), actual: (player.BoxLeft, player.BoxTop));
        Assert.Equal(expected: ((sbyte)0, (sbyte)0), actual: (player.Subpixel.X, player.Subpixel.Y));
        Assert.Equal(expected: (0, 0), actual: (player.Velocity.X, player.Velocity.Y));
        Assert.Equal(expected: velocityY > 0, actual: player.Collision.IsGrounded);
    }

    [Theory]
    [InlineData(64, true)]    // too slow to change pixel, but resting on the floor
    [InlineData(0, true)]
    [InlineData(-64, false)]  // leaving the floor
    public void ABodyFlushOnAFloorIsGroundedUnlessMovingUp(int velocityY, bool grounded)
    {
        Solid(x: 3, y: 3);
        var player = new Player { BoxLeft = 50, BoxTop = 24, Velocity = { Y = velocityY } };

        _command.Execute(player);

        Assert.Equal(expected: 24, actual: player.BoxTop);
        Assert.Equal(expected: grounded, actual: player.Collision.IsGrounded);
        Assert.Equal(expected: grounded ? 0 : velocityY, actual: player.Velocity.Y);
        Assert.Equal(expected: grounded ? 0 : velocityY, actual: player.Subpixel.Y);
    }

    [Fact]
    public void ABodyOnePixelAboveAFloorIsNotGrounded()
    {
        Solid(x: 3, y: 3);
        var player = new Player { BoxLeft = 50, BoxTop = 23, Velocity = { Y = 64 } };

        _command.Execute(player);

        Assert.False(player.Collision.IsGrounded);
        Assert.Equal(expected: 64, actual: player.Velocity.Y);
    }

    // Too slow to change pixel, but already against the wall at tile (3, 3).
    [Theory]
    [InlineData(36, 48)]
    [InlineData(64, -48)]
    public void ABodyFlushAgainstAWallCannotBuildUpSpeedIntoIt(int x, int velocityX)
    {
        Solid(x: 3, y: 3);
        var player = new Player { BoxLeft = x, BoxTop = 44, Velocity = { X = velocityX } };

        _command.Execute(player);

        Assert.Equal(expected: (x, (sbyte)0, 0), actual: (player.BoxLeft, player.Subpixel.X, player.Velocity.X));
    }

    [Theory]
    [InlineData(36, -48)]
    [InlineData(64, 48)]
    public void ABodyFlushAgainstAWallCanMoveAwayFromIt(int x, int velocityX)
    {
        Solid(x: 3, y: 3);
        var player = new Player { BoxLeft = x, BoxTop = 44, Velocity = { X = velocityX } };

        _command.Execute(player);

        Assert.Equal(expected: velocityX, actual: player.Velocity.X);
    }

    [Fact]
    public void SlidingAlongAFloorIsNotBlockedAtTileSeams()
    {
        for (var x = 0; x < 6; x++)
        {
            Solid(x, y: 3);
        }

        var player = new Player { BoxLeft = 2, BoxTop = 24 };

        for (var i = 0; i < 40; i++)
        {
            player.Velocity.X = PlayerTuning.MoveSpeed;
            player.Velocity.Y = ApplyGravity.Gravity;
            _command.Execute(player);

            Assert.Equal(expected: 24, actual: player.BoxTop);
            Assert.True(player.Collision.IsGrounded);
        }

        // 40 * 383 subpixels is 60 px and 20 over.
        Assert.Equal(expected: (62, (sbyte)20), actual: (player.BoxLeft, player.Subpixel.X));
    }

    [Theory]
    [InlineData(2550, 0, true, false)]
    [InlineData(-2550, 0, true, false)]
    [InlineData(0, -2550, false, true)]
    [InlineData(0, 2550, false, false)]
    public void ReportsRunningIntoAWallOrACeiling(int velocityX, int velocityY, bool wall, bool ceiling)
    {
        // Less than one step's move from a tile on every side.
        var player = new Player { BoxLeft = 50, BoxTop = 40, Velocity = { X = velocityX, Y = velocityY } };
        Solid(x: 4, y: 2);
        Solid(x: 2, y: 2);
        Solid(x: 3, y: 1);
        Solid(x: 3, y: 4);

        _command.Execute(player);

        Assert.Equal(expected: wall, actual: player.Collision.HitWall);
        Assert.Equal(expected: ceiling, actual: player.Collision.HitCeiling);
    }

    [Fact]
    public void ForgetsAWallAndACeilingOnceClearOfThem()
    {
        var player = new Player { BoxLeft = 50, BoxTop = 40, Collision = { HitWall = true, HitCeiling = true } };

        _command.Execute(player);

        Assert.False(player.Collision.HitWall);
        Assert.False(player.Collision.HitCeiling);
    }

    // The box's right side is 4 px inside the tile at (3, 3).
    [Theory]
    [InlineData(510, 40, true)]    // further in
    [InlineData(-510, 38, false)]  // out
    public void ABodyAlreadyInAWallMayLeaveItButNotGoFurtherIn(int velocityX, int expectedLeft, bool hitWall)
    {
        Solid(x: 3, y: 3);
        var player = new Player { BoxLeft = 40, BoxTop = 44, Velocity = { X = velocityX } };

        _command.Execute(player);

        Assert.Equal(expected: (expectedLeft, hitWall), actual: (player.BoxLeft, player.Collision.HitWall));
    }
}
