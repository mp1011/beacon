using Beacon.Core.Commands.View;
using Beacon.Core.Models.Actors;
using Beacon.Core.Models.View;

namespace Beacon.Core.Tests.Commands.View;

public sealed class FollowPlayerWithCameraTests
{
    // Camera positions at which the player's centre sits on each deadzone edge, relative to the view.
    private const int DeadzoneLeft = (Camera.ViewWidth - Camera.DeadzoneWidth) / 2;
    private const int DeadzoneRight = (Camera.ViewWidth + Camera.DeadzoneWidth) / 2;
    private const int DeadzoneTop = (Camera.ViewHeight - Camera.DeadzoneHeight) / 2;
    private const int DeadzoneBottom = (Camera.ViewHeight + Camera.DeadzoneHeight) / 2;

    private readonly Camera _camera = new() { Position = { X = 100, Y = 50 } };
    private readonly Player _player = new();
    private readonly FollowPlayerWithCamera _follow;

    public FollowPlayerWithCameraTests()
    {
        _follow = new FollowPlayerWithCamera(_camera, _player);
        PlaceInView(Camera.ViewWidth / 2, Camera.ViewHeight / 2);
    }

    /// <summary>Puts the player's hitbox centre at a point relative to the camera's top-left.</summary>
    private void PlaceInView(int x, int y)
    {
        _player.Position.X = _camera.Position.X + x - _player.Width / 2;
        _player.Position.Y = _camera.Position.Y + y - _player.Height / 2;
    }

    private int CentreInViewX => _player.Position.X + _player.Width / 2 - _camera.Position.X;

    private int CentreInViewY => _player.Position.Y + _player.Height / 2 - _camera.Position.Y;

    private void Step(int count = 1)
    {
        for (var i = 0; i < count; i++)
        {
            _follow.Execute();
        }
    }

    [Theory]
    [InlineData(Camera.ViewWidth / 2, Camera.ViewHeight / 2)]
    [InlineData(DeadzoneLeft, DeadzoneTop)]
    [InlineData(DeadzoneRight, DeadzoneBottom)]
    public void APlayerInsideTheDeadzoneLeavesTheCameraWhereItIs(int x, int y)
    {
        PlaceInView(x, y);

        Step();

        Assert.Equal((100, 50), (_camera.Position.X, _camera.Position.Y));
    }

    [Fact]
    public void APlayerPastTheRightEdgePullsTheCameraRightWithoutOvershootingTheTarget()
    {
        PlaceInView(DeadzoneRight + 80, Camera.ViewHeight / 2);
        var target = _camera.Position.X + 80;

        Step();
        Assert.Equal(100 + 80 / Camera.FollowDivisor, _camera.Position.X);

        var previous = _camera.Position.X;
        for (var i = 0; i < 120; i++)
        {
            Step();
            Assert.InRange(_camera.Position.X, previous, target);
            previous = _camera.Position.X;
        }

        Assert.Equal(target, _camera.Position.X);
        Assert.Equal(DeadzoneRight, CentreInViewX);
        Assert.Equal(50, _camera.Position.Y);
    }

    [Theory]
    [InlineData(DeadzoneLeft - 60, Camera.ViewHeight / 2, DeadzoneLeft, Camera.ViewHeight / 2)]
    [InlineData(Camera.ViewWidth / 2, DeadzoneTop - 40, Camera.ViewWidth / 2, DeadzoneTop)]
    [InlineData(Camera.ViewWidth / 2, DeadzoneBottom + 40, Camera.ViewWidth / 2, DeadzoneBottom)]
    public void APlayerPastAnyOtherEdgeEndsUpBackOnThatEdge(int x, int y, int restX, int restY)
    {
        PlaceInView(x, y);

        Step(120);

        Assert.Equal(restX, CentreInViewX);
        Assert.Equal(restY, CentreInViewY);
    }

    [Theory]
    [InlineData(1, 1)]
    [InlineData(-1, -1)]
    [InlineData(6, 2)]  // a fifth, rounded up
    [InlineData(-6, -2)]
    public void TheLastFewPixelsAreRoundedUpSoTheCameraArrives(int past, int moved)
    {
        PlaceInView((past > 0 ? DeadzoneRight : DeadzoneLeft) + past, Camera.ViewHeight / 2);

        Step();

        Assert.Equal(100 + moved, _camera.Position.X);
    }

    [Fact]
    public void AStationaryPlayerWithTheCameraAtItsTargetCausesNoChange()
    {
        PlaceInView(DeadzoneRight + 33, DeadzoneBottom + 21);
        Step(120);
        var settled = (_camera.Position.X, _camera.Position.Y);

        for (var i = 0; i < 60; i++)
        {
            Step();
            Assert.Equal(settled, (_camera.Position.X, _camera.Position.Y));
        }
    }
}
