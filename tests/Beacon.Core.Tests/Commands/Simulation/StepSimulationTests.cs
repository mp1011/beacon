using Beacon.Core.Commands.Level;
using Beacon.Core.Commands.Simulation;
using Beacon.Core.Commands.View;
using Beacon.Core.Composition;
using Beacon.Core.Models.Actors;
using Beacon.Core.Models.Input;
using Beacon.Core.Models.Level;
using Beacon.Core.Models.Time;
using Beacon.Core.Models.View;
using Microsoft.Extensions.DependencyInjection;

namespace Beacon.Core.Tests.Commands.Simulation;

public sealed class StepSimulationTests : IDisposable
{
    private const float FloorTop = 10 * TileMap.TileSize;

    private readonly ServiceProvider _provider = new ServiceCollection().AddBeaconCore().BuildServiceProvider();
    private readonly Player _player;
    private readonly InputState _input;
    private readonly TileMap _map;

    public StepSimulationTests()
    {
        _player = _provider.GetRequiredService<Player>();
        _input = _provider.GetRequiredService<InputState>();
        _map = _provider.GetRequiredService<TileMap>();
        for (var x = 0; x < 20; x++)
        {
            Solid(x, 10);
        }

        _player.X = 40f;
        _player.Y = FloorTop - _player.Height;
    }

    public void Dispose() => _provider.Dispose();

    private void Solid(int x, int y) => _map.Tiles[new TileCoordinate(x, y)] = TileType.Solid;

    private void Step(int count = 1)
    {
        var step = _provider.GetRequiredService<StepSimulation>();
        for (var i = 0; i < count; i++)
        {
            step.Execute();
        }
    }

    [Fact]
    public void AFallingPlayerComesToRestExactlyOnTheFloor()
    {
        _player.Y = 20f;

        Step(120);

        Assert.Equal(FloorTop, _player.Y + _player.Height);
        Assert.True(_player.IsGrounded);
        Assert.Equal(0f, _player.VelocityY);
    }

    [Fact]
    public void WalkingRightStopsFlushAgainstAWallWithoutEverOverlappingIt()
    {
        Solid(6, 9);
        Solid(6, 8);
        _input.RightHeld = true;

        for (var i = 0; i < 120; i++)
        {
            Step();
            Assert.True(_player.X + _player.Width <= 6 * TileMap.TileSize);
        }

        Assert.Equal(6 * TileMap.TileSize, _player.X + _player.Width);
    }

    [Fact]
    public void SixtyStepsWithRightHeldMovesThePlayerOneSecondOfDistance()
    {
        _input.RightHeld = true;

        Step(60);

        Assert.Equal(40f + Player.MoveSpeed, _player.X, 3);
    }

    [Fact]
    public void AJumpReachesTheConfiguredHeightAndLandsAgain()
    {
        Step();
        var startY = _player.Y;
        _input.JumpPressed = true;

        var apex = startY;
        for (var i = 0; i < 120; i++)
        {
            Step();
            apex = Math.Min(apex, _player.Y);
        }

        Assert.InRange(startY - apex, Player.JumpHeight - 0.5f, Player.JumpHeight + 0.5f);
        Assert.Equal(startY, _player.Y);
        Assert.True(_player.IsGrounded);
    }

    [Fact]
    public void PressingJumpInTheAirNeitherJumpsNorIsRememberedForLanding()
    {
        _player.Y = FloorTop - _player.Height - 20f;
        _input.JumpPressed = true;

        for (var i = 0; i < 60; i++)
        {
            Step();
            Assert.True(_player.VelocityY >= 0f);
        }

        Assert.True(_player.IsGrounded);
    }

    [Fact]
    public void AJumpUnderACeilingStopsAtItAndFallsBack()
    {
        Solid(2, 7); // bottom edge at 128, 8 px above the standing player's head
        Solid(3, 7);
        Step();
        _input.JumpPressed = true;

        var apex = _player.Y;
        for (var i = 0; i < 10; i++)
        {
            Step();
            apex = Math.Min(apex, _player.Y);
        }

        Assert.Equal(8 * TileMap.TileSize, apex);
        Assert.True(_player.VelocityY > 0f || _player.IsGrounded);

        Step(30);
        Assert.Equal(FloorTop, _player.Y + _player.Height);
    }

    [Fact]
    public void TheCameraFollowsThePlayersPositionFromTheSameStep()
    {
        var camera = _provider.GetRequiredService<Camera>();
        _provider.GetRequiredService<CenterCameraOnPlayer>().Execute();
        var startX = camera.X;
        // Centre starts on the deadzone's right edge, so only this step's movement takes it past.
        camera.X -= Camera.DeadzoneWidth / 2f;
        _input.RightHeld = true;

        Step();

        var moved = Player.MoveSpeed * (float)FixedStepAccumulator.StepSeconds;
        Assert.Equal(startX - Camera.DeadzoneWidth / 2f + moved * Camera.FollowFactor, camera.X, 3);
    }

    [Theory]
    [InlineData(40f, false)]
    [InlineData(250f, true)]
    public void AWalkingPlayerDoesNotShimmerOnScreenOnceTheCameraIsFollowing(float startX, bool left)
    {
        var camera = _provider.GetRequiredService<Camera>();
        _player.X = startX;
        _provider.GetRequiredService<CenterCameraOnPlayer>().Execute();
        _input.LeftHeld = left;
        _input.RightHeld = !left;
        Step(80);
        var column = camera.ScreenX(_player.X);

        for (var i = 0; i < 30; i++)
        {
            Step();
            Assert.Equal(column, camera.ScreenX(_player.X));
        }
    }

    [Fact]
    public void ASpawnedPlayerStandsWhereTheMapPutsThem()
    {
        _provider.GetRequiredService<ParseLevelMap>().Execute("P\n.\n#");
        _provider.GetRequiredService<SpawnPlayer>().Execute();

        Step(60);

        Assert.Equal(2 * TileMap.TileSize, _player.Y + _player.Height);
        Assert.True(_player.IsGrounded);
    }
}
