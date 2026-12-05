namespace Beacon.Core.Tests.Commands.Simulation;

public sealed class StepSimulationTests : IDisposable
{
    private const int FloorTop = 10 * TileMap.TileSize;

    private readonly ServiceProvider _provider = new ServiceCollection().AddBeaconCore().BuildServiceProvider();
    private readonly Player _player;
    private readonly InputState _input;
    private readonly TileMap _map;

    public StepSimulationTests()
    {
        _player = _provider.GetRequiredService<Player>();
        _input = _provider.GetRequiredService<InputState>();
        _map = _provider.GetRequiredService<TileMap>();
        _provider.GetRequiredService<PlaceTileRegions>().Execute(TestTileMaps.Open().Regions);
        for (var x = 0; x < 20; x++)
        {
            Solid(x, 10);
        }

        _player.Position.X = 40;
        _player.Position.Y = FloorTop - _player.Height;
    }

    public void Dispose() => _provider.Dispose();

    private void Solid(int x, int y) => _map.SetSolid(x, y);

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
        _player.Position.Y = 20;

        Step(120);

        Assert.Equal(FloorTop, _player.Position.Y + _player.Height);
        Assert.True(_player.Collision.IsGrounded);
        Assert.Equal(0, _player.Velocity.Y);
    }

    [Fact]
    public void AStandingPlayerIsGroundedOnEveryStep()
    {
        for (var i = 0; i < 30; i++)
        {
            Step();
            Assert.True(_player.Collision.IsGrounded);
            Assert.Equal(FloorTop, _player.Position.Y + _player.Height);
        }
    }

    [Fact]
    public void WalkingOffALedgeStartsAFall()
    {
        _player.Position.X = 19 * TileMap.TileSize;
        _input.RightHeld = true;

        Step(30);

        Assert.False(_player.Collision.IsGrounded);
        Assert.True(_player.Position.Y + _player.Height > FloorTop);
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
            Assert.True(_player.Position.X + _player.Width <= 6 * TileMap.TileSize);
        }

        Assert.Equal(6 * TileMap.TileSize, _player.Position.X + _player.Width);
    }

    [Fact]
    public void SixtyStepsWithRightHeldMovesThePlayerOneSecondOfDistance()
    {
        _input.RightHeld = true;

        Step(60);

        // 60 * 383 subpixels is 90 px and 30 over.
        Assert.Equal((130, (sbyte)30), (_player.Position.X, _player.Subpixel.X));
    }

    [Fact]
    public void AJumpReachesTheConfiguredHeightAndLandsAgain()
    {
        Step();
        var startY = _player.Position.Y;
        _input.JumpPressed = true;

        var apex = startY;
        for (var i = 0; i < 120; i++)
        {
            Step();
            apex = Math.Min(apex, _player.Position.Y);
        }

        Assert.Equal(Player.JumpHeight, startY - apex);
        Assert.Equal(startY, _player.Position.Y);
        Assert.True(_player.Collision.IsGrounded);
    }

    [Fact]
    public void PressingJumpInTheAirNeitherJumpsNorIsRememberedForLanding()
    {
        _player.Position.Y = FloorTop - _player.Height - 20;
        _input.JumpPressed = true;

        for (var i = 0; i < 60; i++)
        {
            Step();
            Assert.True(_player.Velocity.Y >= 0);
        }

        Assert.True(_player.Collision.IsGrounded);
    }

    [Fact]
    public void AJumpUnderACeilingStopsAtItAndFallsBack()
    {
        Solid(2, 7); // bottom edge at 128, 8 px above the standing player's head
        Solid(3, 7);
        Step();
        _input.JumpPressed = true;

        var apex = _player.Position.Y;
        for (var i = 0; i < 10; i++)
        {
            Step();
            apex = Math.Min(apex, _player.Position.Y);
        }

        Assert.Equal(8 * TileMap.TileSize, apex);
        Assert.True(_player.Velocity.Y > 0 || _player.Collision.IsGrounded);

        Step(30);
        Assert.Equal(FloorTop, _player.Position.Y + _player.Height);
    }

    [Fact]
    public void TheCameraFollowsThePlayersPositionFromTheSameStep()
    {
        var camera = _provider.GetRequiredService<Camera>();
        _provider.GetRequiredService<CenterCameraOnPlayer>().Execute();
        var startX = camera.Position.X;
        // Centre starts on the deadzone's right edge, so only this step's movement takes it past.
        camera.Position.X -= Camera.DeadzoneWidth / 2;
        _input.RightHeld = true;

        Step();

        Assert.Equal(startX - Camera.DeadzoneWidth / 2 + 1, camera.Position.X);
    }

    [Theory]
    [InlineData(40, false, Player.MoveSpeed)]
    [InlineData(250, true, Player.MoveSpeed)]
    [InlineData(40, false, 100)] // slower than a pixel per step
    [InlineData(40, false, 640)]
    public void AWalkingPlayerDoesNotShimmerOnScreenOnceTheCameraIsFollowing(int startX, bool left, int speed)
    {
        var camera = _provider.GetRequiredService<Camera>();
        var move = _provider.GetRequiredService<MoveWithTileCollision>();
        var follow = _provider.GetRequiredService<FollowPlayerWithCamera>();
        _player.Position.X = startX;
        _provider.GetRequiredService<CenterCameraOnPlayer>().Execute();

        void Walk()
        {
            _player.Velocity.X = left ? -speed : speed;
            move.Execute(_player);
            follow.Execute();
        }

        for (var i = 0; i < 200; i++)
        {
            Walk();
        }

        var column = _player.Position.X - camera.Position.X;
        for (var i = 0; i < 60; i++)
        {
            Walk();
            Assert.Equal(column, _player.Position.X - camera.Position.X);
        }
    }

    [Fact]
    public void APlayerFallingAtFullSpeedHoldsStillOnScreen()
    {
        var camera = _provider.GetRequiredService<Camera>();
        _player.Position.X = 1000; // clear of the floor
        _provider.GetRequiredService<CenterCameraOnPlayer>().Execute();
        Step(120);
        var row = _player.Position.Y - camera.Position.Y;

        for (var i = 0; i < 30; i++)
        {
            Step();
            Assert.Equal(row, _player.Position.Y - camera.Position.Y);
        }
    }

    private DummyTestNPC StandNpcAt(int x)
    {
        var npc = _provider.GetRequiredService<DummyTestNPC>();
        npc.Position.X = x;
        npc.Position.Y = FloorTop - npc.Height;
        return npc;
    }

    [Fact]
    public void AFallingNpcComesToRestExactlyOnTheFloor()
    {
        var npc = StandNpcAt(40);
        npc.Position.Y = 20;

        Step(120);

        Assert.Equal(FloorTop, npc.Position.Y + npc.Height);
        Assert.True(npc.Collision.IsGrounded);
        Assert.Equal(0, npc.Velocity.Y);
    }

    [Theory]
    [InlineData(100)]
    [InlineData(4)]
    public void TheNpcWalksUpToThePlayerAndThenHoldsStill(int startX)
    {
        var npc = StandNpcAt(startX);

        Step(100);

        for (var i = 0; i < 30; i++)
        {
            Step();
            Assert.Equal(_player.Position.X, npc.Position.X);
        }
    }

    [Fact]
    public void AWallStopsTheNpc()
    {
        for (var y = 5; y < 10; y++)
        {
            Solid(6, y);
        }

        var npc = StandNpcAt(130);

        for (var i = 0; i < 170; i++)
        {
            Step();
            Assert.True(npc.Position.X >= 7 * TileMap.TileSize);
        }

        Assert.Equal(7 * TileMap.TileSize, npc.Position.X);
    }

    [Fact]
    public void TheNpcJumpsToItsJumpHeightAfterThreeSecondsAndLandsAgain()
    {
        var npc = StandNpcAt(40);
        var startY = npc.Position.Y;

        Step(179);
        Assert.Equal(startY, npc.Position.Y);

        var apex = startY;
        for (var i = 0; i < 120; i++)
        {
            Step();
            apex = Math.Min(apex, npc.Position.Y);
        }

        Assert.Equal(DummyTestNPC.JumpHeight, startY - apex);
        Assert.Equal(startY, npc.Position.Y);
        Assert.True(npc.Collision.IsGrounded);
    }

    [Fact]
    public void ASpawnedPlayerStandsWhereTheMapPutsThem()
    {
        // Outside the level is solid, so the 24 px player needs the empty row above its spawn tile.
        _provider.GetRequiredService<ParseLevelMap>().Execute(".\nP\n.\n#");
        _provider.GetRequiredService<SpawnActors>().Execute();

        Step(60);

        Assert.Equal(3 * TileMap.TileSize, _player.Position.Y + _player.Height);
        Assert.True(_player.Collision.IsGrounded);
    }

    [Fact]
    public void ThePlayersIdleAnimationAdvancesWhileTheyWalk()
    {
        var sprite = _provider.GetRequiredService<PlayerSprite>();
        sprite.Sheet = TestSpriteSheets.Idle(4);
        _input.RightHeld = true;

        Step(PlayerSprite.FrameSteps - 1);
        Assert.Equal(0, sprite.Frame);

        Step(1);
        Assert.Equal(1, sprite.Frame);
    }
}
