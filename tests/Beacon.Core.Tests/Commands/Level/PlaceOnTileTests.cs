using Beacon.Core.Commands.Level;
using Beacon.Core.Models.Actors;
using Beacon.Core.Models.Level;

namespace Beacon.Core.Tests.Commands.Level;

public class PlaceOnTileTests
{
    [Fact]
    public void CentresTheBodyOnTheTileAtRestWithFeetOnItsBottomEdge()
    {
        var player = new Player { VelocityX = 5, VelocityY = 5, SubpixelX = 5, SubpixelY = -5 };

        new PlaceOnTile().Execute(player, new TileCoordinate(3, 5));

        Assert.Equal((3 * 16 + 2, 6 * 16 - 24), (player.X, player.Y));
        Assert.Equal((0, 0), (player.VelocityX, player.VelocityY));
        Assert.Equal(((sbyte)0, (sbyte)0), (player.SubpixelX, player.SubpixelY));
    }
}
