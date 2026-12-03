using Beacon.Core.Commands.View;
using Beacon.Core.Models.Actors;
using Beacon.Core.Models.View;

namespace Beacon.Core.Tests.Commands.View;

public sealed class CenterCameraOnPlayerTests
{
    [Fact]
    public void ThePlayersCentreLandsInTheMiddleOfTheView()
    {
        var camera = new Camera();
        var player = new Player { X = 500f, Y = 296f };

        new CenterCameraOnPlayer(camera, player).Execute();

        Assert.Equal(506f - Camera.ViewWidth / 2f, camera.X);
        Assert.Equal(308f - Camera.ViewHeight / 2f, camera.Y);
    }
}
