namespace Beacon.Core.Tests.Commands.Level;

public class PlaceOnTileTests
{
    [Fact]
    public void CentresTheBodyOnTheTileAtRestWithFeetOnItsBottomEdge()
    {
        var player = new Player { Velocity = { X = 5, Y = 5 }, Subpixel = { X = 5, Y = -5 } };

        new PlaceOnTile().Execute(player, new TileCoordinate(3, 5));

        Assert.Equal((3 * 16 + 2, 6 * 16 - 24), (player.Position.X, player.Position.Y));
        Assert.Equal((0, 0), (player.Velocity.X, player.Velocity.Y));
        Assert.Equal(((sbyte)0, (sbyte)0), (player.Subpixel.X, player.Subpixel.Y));
    }

    [Fact]
    public void ForgetsThatTheBodyWasGrounded()
    {
        var player = new Player { Collision = { IsGrounded = true } };

        new PlaceOnTile().Execute(player, new TileCoordinate(3, 5));

        Assert.False(player.Collision.IsGrounded);
    }
}
