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

        _player.BoxLeft = 40;
        _player.BoxTop = FloorTop - _player.Height;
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
        _player.BoxTop = 20;

        Step(120);

        Assert.Equal(FloorTop, _player.BoxBottom);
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
            Assert.Equal(FloorTop, _player.BoxBottom);
        }
    }

    [Fact]
    public void WalkingOffALedgeStartsAFall()
    {
        _player.BoxLeft = 19 * TileMap.TileSize;
        _input.RightHeld = true;

        Step(30);

        Assert.False(_player.Collision.IsGrounded);
        Assert.True(_player.BoxBottom > FloorTop);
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
            Assert.True(_player.BoxRight <= 6 * TileMap.TileSize);
        }

        Assert.Equal(6 * TileMap.TileSize, _player.BoxRight);
    }

    [Fact]
    public void SixtyStepsWithRightHeldMovesThePlayerOneSecondOfDistance()
    {
        _input.RightHeld = true;

        Step(60);

        // 60 * 383 subpixels is 90 px and 30 over.
        Assert.Equal((130, (sbyte)30), (_player.BoxLeft, _player.Subpixel.X));
    }

    [Fact]
    public void AJumpReachesTheConfiguredHeightAndLandsAgain()
    {
        Step();
        var startY = _player.BoxTop;
        _input.JumpPressed = true;

        var apex = startY;
        for (var i = 0; i < 120; i++)
        {
            Step();
            apex = Math.Min(apex, _player.BoxTop);
        }

        Assert.Equal(Player.JumpHeight, startY - apex);
        Assert.Equal(startY, _player.BoxTop);
        Assert.True(_player.Collision.IsGrounded);
    }

    [Fact]
    public void PressingJumpInTheAirNeitherJumpsNorIsRememberedForLanding()
    {
        _player.BoxTop = FloorTop - _player.Height - 20;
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

        var apex = _player.BoxTop;
        for (var i = 0; i < 10; i++)
        {
            Step();
            apex = Math.Min(apex, _player.BoxTop);
        }

        Assert.Equal(8 * TileMap.TileSize, apex);
        Assert.True(_player.Velocity.Y > 0 || _player.Collision.IsGrounded);

        Step(30);
        Assert.Equal(FloorTop, _player.BoxBottom);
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
        _player.BoxLeft = startX;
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

        var column = _player.BoxLeft - camera.Position.X;
        for (var i = 0; i < 60; i++)
        {
            Walk();
            Assert.Equal(column, _player.BoxLeft - camera.Position.X);
        }
    }

    [Fact]
    public void APlayerFallingAtFullSpeedHoldsStillOnScreen()
    {
        var camera = _provider.GetRequiredService<Camera>();
        _player.BoxLeft = 1000; // clear of the floor
        _provider.GetRequiredService<CenterCameraOnPlayer>().Execute();
        Step(120);
        var row = _player.BoxTop - camera.Position.Y;

        for (var i = 0; i < 30; i++)
        {
            Step();
            Assert.Equal(row, _player.BoxTop - camera.Position.Y);
        }
    }

    private DummyTestNPC StandNpcAt(int x)
    {
        var npc = _provider.GetRequiredService<DummyTestNPC>();
        npc.BoxLeft = x;
        npc.BoxTop = FloorTop - npc.Height;
        return npc;
    }

    [Fact]
    public void AFallingNpcComesToRestExactlyOnTheFloor()
    {
        var npc = StandNpcAt(40);
        npc.BoxTop = 20;

        Step(120);

        Assert.Equal(FloorTop, npc.BoxBottom);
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
            Assert.Equal(_player.BoxLeft, npc.BoxLeft);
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
            Assert.True(npc.BoxLeft >= 7 * TileMap.TileSize);
        }

        Assert.Equal(7 * TileMap.TileSize, npc.BoxLeft);
    }

    [Fact]
    public void TheNpcJumpsToItsJumpHeightAfterThreeSecondsAndLandsAgain()
    {
        var npc = StandNpcAt(40);
        var startY = npc.BoxTop;

        Step(179);
        Assert.Equal(startY, npc.BoxTop);

        var apex = startY;
        for (var i = 0; i < 120; i++)
        {
            Step();
            apex = Math.Min(apex, npc.BoxTop);
        }

        Assert.Equal(DummyTestNPC.JumpHeight, startY - apex);
        Assert.Equal(startY, npc.BoxTop);
        Assert.True(npc.Collision.IsGrounded);
    }

    [Fact]
    public void ASpawnedPlayerStandsWhereTheMapPutsThem()
    {
        // Outside the level is solid, so the 24 px player needs the empty row above its spawn tile.
        _provider.GetRequiredService<ParseLevelMap>().Execute(".\nP\n.\n#");
        _provider.GetRequiredService<SpawnActors>().Execute();

        Step(60);

        Assert.Equal(3 * TileMap.TileSize, _player.BoxBottom);
        Assert.True(_player.Collision.IsGrounded);
    }

    [Fact]
    public void AHeroStandsWithItsBoxOnTheFloorAndItsOriginWhereTheSpriteSaysBelowIt()
    {
        // The hero sheet's hitbox ends 2 px above its origin (the frame's bottom-middle).
        _player.RightFacingBoxOffset = new PixelPoint(-6, -26);
        _player.BoxTop = FloorTop - _player.Height - 10;

        Step(60);

        Assert.True(_player.Collision.IsGrounded);
        Assert.Equal(FloorTop, _player.BoxBottom);
        Assert.Equal(FloorTop + 2, _player.Position.Y);
    }

    [Fact]
    public void PressingTowardAWallBehindTurnsThePlayerWithoutMovingThem()
    {
        Solid(1, 9);
        _player.BoxLeft = 2 * TileMap.TileSize;
        _input.LeftHeld = true;

        Step();

        Assert.True(_player.FacingLeft);
        Assert.Equal(2 * TileMap.TileSize, _player.BoxLeft);
    }

    private ActorSprite LoadSprite()
    {
        var sprite = _provider.GetRequiredService<ActorSprite>();
        sprite.Sheet = TestSpriteSheets.IdleAndWalk(4);
        sprite.Animation = PlayerAnimations.Idle;
        return sprite;
    }

    [Fact]
    public void ThePlayersIdleAnimationAdvancesWhileTheyStandStill()
    {
        var sprite = LoadSprite();

        Step(ActorSprite.FrameSteps - 1);
        Assert.Equal(0, sprite.Frame);

        Step(1);
        Assert.Equal((PlayerAnimations.Idle, 1), (sprite.Animation, sprite.Frame));
    }

    [Fact]
    public void ThePlayerWalksWhileADirectionIsHeldAndIdlesOnRelease()
    {
        var sprite = LoadSprite();

        _input.RightHeld = true;
        Step(ActorSprite.FrameSteps);
        Assert.Equal((PlayerAnimations.Walk, 1), (sprite.Animation, sprite.Frame));

        _input.RightHeld = false;
        Step(1);
        Assert.Equal((PlayerAnimations.Idle, 0), (sprite.Animation, sprite.Frame));
    }

    [Fact]
    public void APlayerPushingIntoAWallIdles()
    {
        var sprite = LoadSprite();
        Solid(5, 9);
        _input.RightHeld = true;

        Step(60);

        Assert.Equal(PlayerAnimations.Idle, sprite.Animation);
    }
}
