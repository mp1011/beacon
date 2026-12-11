namespace Beacon.Core.Tests.Commands.Level;

public class PlaceOnTileTests
{
    [Fact]
    public void CentresTheBodyOnTheTileAtRestWithFeetOnItsBottomEdge()
    {
        var player = new Player { Velocity = { X = 5, Y = 5 }, Subpixel = { X = 5, Y = -5 } };

        new PlaceOnTile().Execute(body: player, new TileCoordinate(X: 3, Y: 5));

        Assert.Equal(expected: (3 * 16 + 2, 6 * 16 - 24), actual: (player.BoxLeft, player.BoxTop));
        Assert.Equal(expected: (0, 0), actual: (player.Velocity.X, player.Velocity.Y));
        Assert.Equal(expected: ((sbyte)0, (sbyte)0), actual: (player.Subpixel.X, player.Subpixel.Y));
    }

    [Fact]
    public void ForgetsThatTheBodyWasGrounded()
    {
        var player = new Player { Collision = { IsGrounded = true } };

        new PlaceOnTile().Execute(body: player, new TileCoordinate(X: 3, Y: 5));

        Assert.False(player.Collision.IsGrounded);
    }
}
