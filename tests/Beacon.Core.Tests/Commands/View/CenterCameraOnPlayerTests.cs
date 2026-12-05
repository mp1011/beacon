namespace Beacon.Core.Tests.Commands.View;

public sealed class CenterCameraOnPlayerTests
{
    [Fact]
    public void ThePlayersCentreLandsInTheMiddleOfTheView()
    {
        var camera = new Camera();
        var player = new Player { BoxLeft = 500, BoxTop = 296 };

        new CenterCameraOnPlayer(camera, player).Execute();

        Assert.Equal(506 - Camera.ViewWidth / 2, camera.Position.X);
        Assert.Equal(308 - Camera.ViewHeight / 2, camera.Position.Y);
    }
}
