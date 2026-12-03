using Beacon.Core.Commands.Level;
using Beacon.Core.Models.Actors;
using Beacon.Core.Models.Level;

namespace Beacon.Core.Tests.Commands.Level;

public class SpawnPlayerTests
{
    [Fact]
    public void CentresThePlayerOnTheSpawnTileWithFeetOnItsBottomEdge()
    {
        var map = new TileMap { Spawn = new TileCoordinate(3, 5) };
        var player = new Player { VelocityX = 5f, VelocityY = 5f };

        new SpawnPlayer(map, player).Execute();

        Assert.Equal(3 * 16 + 2, player.X);
        Assert.Equal(6 * 16 - 24, player.Y);
        Assert.Equal(0f, player.VelocityX);
        Assert.Equal(0f, player.VelocityY);
    }
}
