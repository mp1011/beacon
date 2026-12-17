namespace Beacon.Core.Tests.Integration;

/// <summary>Bodies moving about a platform. The tile at (3, 3) spans 48..64 on both axes; the player is 12x24.</summary>
public class PlatformTests
{
    private const int Top = 48;

    private readonly TileMap _map = TestTileMaps.Open();

    public PlatformTests() => _map.SetPlatform(x: 3, y: 3);

    private static Player At(int x, int bottom, int velocityX = 0, int velocityY = 0)
    {
        var player = new Player { Velocity = { X = velocityX, Y = velocityY } };
        ((IBounded)player).BoxLeft = x;
        ((IBounded)player).BoxTop = bottom - player.Height;
        return player;
    }

    [Theory]
    [InlineData(Top - 1, 510)]   // crossing the top
    [InlineData(Top, 510)]       // leaving from the top
    public void AFallingBodyLandsOnTop(int bottom, int velocityY)
    {
        var player = At(x: 50, bottom, velocityY: velocityY);

        _map.Collider().Execute(player);

        Assert.Equal(expected: Top, actual: player.BoxBottom);
        Assert.Equal(expected: (true, true), actual: (player.Collision.IsGrounded, player.Collision.OnPlatform));
        Assert.Equal(expected: (0, (sbyte)0), actual: (player.Velocity.Y, player.Subpixel.Y));
    }

    [Fact]
    public void ABodyRestingOnTopStaysThereUnderGravity()
    {
        var player = At(x: 50, bottom: Top);
        var move = new MoveBody(new ApplyGravity(), moveWithTileCollision: _map.Collider());

        for (var step = 0; step < 30; step++)
        {
            move.Execute(player);

            Assert.Equal(expected: (Top, true), actual: (player.BoxBottom, player.Collision.IsGrounded));
        }
    }

    [Theory]
    [InlineData(35, 56, 510, 0)]    // from the left, level with the tile
    [InlineData(65, 56, -510, 0)]   // from the right
    [InlineData(50, 65, 0, -510)]   // head first from below
    [InlineData(50, 55, 0, -510)]   // rising out of the top
    [InlineData(50, 56, 0, 510)]    // falling from inside it
    public void NothingElseIsStopped(int x, int bottom, int velocityX, int velocityY)
    {
        var player = At(x, bottom, velocityX, velocityY);

        _map.Collider().Execute(player);

        Assert.Equal(
            expected: (x + velocityX / 255, bottom + velocityY / 255),
            actual: (player.BoxLeft, player.BoxBottom)
        );
        Assert.False(player.Collision.IsGrounded);
        Assert.False(player.Collision.HitWall);
        Assert.False(player.Collision.HitCeiling);
    }

    [Fact]
    public void ABodyAlsoOnSolidGroundIsNotOnlyOnAPlatform()
    {
        _map.SetSolid(x: 4, y: 3);
        var player = At(x: 58, bottom: Top);

        _map.Collider().Execute(player);

        Assert.Equal(expected: (true, false), actual: (player.Collision.IsGrounded, player.Collision.OnPlatform));
    }

    [Fact]
    public void LeavingThePlatformClearsTheFlag()
    {
        var player = At(x: 50, bottom: Top, velocityY: -510);
        player.Collision.OnPlatform = true;

        _map.Collider().Execute(player);

        Assert.False(player.Collision.OnPlatform);
    }

    [Fact]
    public void PushingABodyDownStopsItOnTop()
    {
        var upper = At(x: 50, bottom: Top - 4);
        var lower = At(x: 50, bottom: Top - 2);
        var upperBefore = new PixelRect(X: 50, Y: upper.BoxTop - 30, upper.Width, upper.Height);
        var lowerBefore = new PixelRect(X: 50, Y: upperBefore.Y + upperBefore.Height, lower.Width, lower.Height);

        _map.Separator().Execute(first: upper, firstBefore: upperBefore, second: lower, secondBefore: lowerBefore);

        Assert.Equal(expected: Top, actual: lower.BoxBottom);
        Assert.Equal(expected: lower.BoxTop, actual: upper.BoxBottom);
    }

    [Fact]
    public void DownAndJumpDropsThePlayerThroughAndTheyKeepFalling()
    {
        var player = At(x: 50, bottom: Top);
        var input = new InputState();
        var move = new MoveBody(new ApplyGravity(), moveWithTileCollision: _map.Collider());
        move.Execute(player);
        (input.DownHeld, input.JumpPressed, input.JumpHeld) = (true, true, true);

        for (var step = 0; step < 20; step++)
        {
            new ApplyPlayerInput(
                new SetPlayerCrouch(player, input),
                new SetPlayerHorizontalVelocity(player, input),
                new TurnPlayer(player, input),
                new ApplyPlayerJump(
                    new DropThroughPlatform(player, input),
                    new StartPlayerJump(player, input, new LaunchJump()),
                    new CutPlayerJump(player, input)
                )
            ).Execute();
            move.Execute(player);
        }

        Assert.True(player.BoxTop > Top);
    }
}
