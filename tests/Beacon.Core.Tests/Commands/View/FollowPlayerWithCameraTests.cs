using Beacon.Core.Commands.View;
using Beacon.Core.Models.Actors;
using Beacon.Core.Models.View;

namespace Beacon.Core.Tests.Commands.View;

public sealed class FollowPlayerWithCameraTests
{
    // Camera positions at which the player's centre sits on each deadzone edge, relative to the view.
    private const float DeadzoneLeft = (Camera.ViewWidth - Camera.DeadzoneWidth) / 2f;
    private const float DeadzoneRight = (Camera.ViewWidth + Camera.DeadzoneWidth) / 2f;
    private const float DeadzoneTop = (Camera.ViewHeight - Camera.DeadzoneHeight) / 2f;
    private const float DeadzoneBottom = (Camera.ViewHeight + Camera.DeadzoneHeight) / 2f;

    private readonly Camera _camera = new() { X = 100f, Y = 50f };
    private readonly Player _player = new();
    private readonly FollowPlayerWithCamera _follow;

    public FollowPlayerWithCameraTests()
    {
        _follow = new FollowPlayerWithCamera(_camera, _player);
        PlaceInView(Camera.ViewWidth / 2f, Camera.ViewHeight / 2f);
    }

    /// <summary>Puts the player's hitbox centre at a point relative to the camera's top-left.</summary>
    private void PlaceInView(float x, float y)
    {
        _player.X = _camera.X + x - _player.Width / 2f;
        _player.Y = _camera.Y + y - _player.Height / 2f;
    }

    private float CentreInViewX => _player.X + _player.Width / 2f - _camera.X;

    private float CentreInViewY => _player.Y + _player.Height / 2f - _camera.Y;

    private void Step(int count = 1)
    {
        for (var i = 0; i < count; i++)
        {
            _follow.Execute();
        }
    }

    [Theory]
    [InlineData(Camera.ViewWidth / 2f, Camera.ViewHeight / 2f)]
    [InlineData(DeadzoneLeft, DeadzoneTop)]
    [InlineData(DeadzoneRight, DeadzoneBottom)]
    public void APlayerInsideTheDeadzoneLeavesTheCameraWhereItIs(float x, float y)
    {
        PlaceInView(x, y);

        Step();

        Assert.Equal((100f, 50f), (_camera.X, _camera.Y));
    }

    [Fact]
    public void APlayerPastTheRightEdgePullsTheCameraRightWithoutOvershootingTheTarget()
    {
        PlaceInView(DeadzoneRight + 80f, Camera.ViewHeight / 2f);
        var target = _camera.X + 80f;

        Step();
        Assert.Equal(100f + 80f * Camera.FollowFactor, _camera.X, 3);

        var previous = _camera.X;
        for (var i = 0; i < 120; i++)
        {
            Step();
            Assert.InRange(_camera.X, previous, target);
            previous = _camera.X;
        }

        Assert.Equal(target, _camera.X);
        Assert.Equal(DeadzoneRight, CentreInViewX, 3);
        Assert.Equal(50f, _camera.Y);
    }

    [Theory]
    [InlineData(DeadzoneLeft - 60f, Camera.ViewHeight / 2f, DeadzoneLeft, Camera.ViewHeight / 2f)]
    [InlineData(Camera.ViewWidth / 2f, DeadzoneTop - 40f, Camera.ViewWidth / 2f, DeadzoneTop)]
    [InlineData(Camera.ViewWidth / 2f, DeadzoneBottom + 40f, Camera.ViewWidth / 2f, DeadzoneBottom)]
    public void APlayerPastAnyOtherEdgeEndsUpBackOnThatEdge(float x, float y, float restX, float restY)
    {
        PlaceInView(x, y);

        Step(120);

        Assert.Equal(restX, CentreInViewX, 3);
        Assert.Equal(restY, CentreInViewY, 3);
    }

    [Fact]
    public void AStationaryPlayerWithTheCameraAtItsTargetCausesNoChange()
    {
        PlaceInView(DeadzoneRight + 33.3f, DeadzoneBottom + 21.7f);
        Step(120);
        var settled = (_camera.X, _camera.Y);

        for (var i = 0; i < 60; i++)
        {
            Step();
            Assert.Equal(settled, (_camera.X, _camera.Y));
        }
    }
}
