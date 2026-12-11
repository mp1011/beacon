namespace Beacon.Core.Tests.Commands.Simulation;

public sealed class StepSimulationTests : StepSimulationFixture
{
    [Fact]
    public void AFallingPlayerComesToRestExactlyOnTheFloor()
    {
        _player.BoxTop = 20;

        Step(120);

        Assert.Equal(expected: FloorTop, actual: _player.BoxBottom);
        Assert.True(_player.Collision.IsGrounded);
        Assert.Equal(expected: 0, actual: _player.Velocity.Y);
    }

    [Fact]
    public void AStandingPlayerIsGroundedOnEveryStep()
    {
        for (var i = 0; i < 30; i++)
        {
            Step();
            Assert.True(_player.Collision.IsGrounded);
            Assert.Equal(expected: FloorTop, actual: _player.BoxBottom);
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
        Solid(x: 6, y: 9);
        Solid(x: 6, y: 8);
        _input.RightHeld = true;

        for (var i = 0; i < 120; i++)
        {
            Step();
            Assert.True(_player.BoxRight <= 6 * TileMap.TileSize);
        }

        Assert.Equal(expected: 6 * TileMap.TileSize, actual: _player.BoxRight);
    }

    [Fact]
    public void SixtyStepsWithRightHeldMovesThePlayerOneSecondOfDistance()
    {
        _input.RightHeld = true;

        Step(60);

        // 60 * 383 subpixels is 90 px and 30 over.
        // 8 steps speeding up to 383 subpixels (1727 in all), then 52 at full speed: 21643, or 85 px less 32.
        Assert.Equal(expected: (125, (sbyte)-32), actual: (_player.BoxLeft, _player.Subpixel.X));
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
        _player.Velocity.X = Player.MoveSpeed; // already up to speed

        Step();

        Assert.Equal(expected: startX - Camera.DeadzoneWidth / 2 + 1, actual: camera.Position.X);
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
            Assert.Equal(expected: column, actual: _player.BoxLeft - camera.Position.X);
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
            Assert.Equal(expected: row, actual: _player.BoxTop - camera.Position.Y);
        }
    }

    private Orc StandOrcAt(int x)
    {
        var orc = _provider.GetRequiredService<Orc>();
        orc.BoxLeft = x;
        orc.BoxTop = FloorTop - orc.Height;
        return orc;
    }

    [Fact]
    public void AFallingOrcComesToRestExactlyOnTheFloor()
    {
        var orc = StandOrcAt(100);
        orc.BoxTop = 20;

        Step(120);

        Assert.Equal(expected: FloorTop, actual: orc.BoxBottom);
        Assert.True(orc.Collision.IsGrounded);
        Assert.Equal(expected: 0, actual: orc.Velocity.Y);
    }

    [Fact]
    public void AnOrcStandingAgainstAWallDoesNotMove()
    {
        for (var y = 5; y < 10; y++)
        {
            Solid(x: 6, y);
        }

        var orc = StandOrcAt(7 * TileMap.TileSize);

        for (var i = 0; i < 30; i++)
        {
            orc.Walk(-1);
            Step();
            Assert.Equal(expected: 7 * TileMap.TileSize, actual: orc.BoxLeft);
        }
    }

    [Fact]
    public void AnOrcWithTheFarAwayPlayerStaysWhereItStands()
    {
        var orc = StandOrcAt(100);
        _player.BoxLeft = 100 + 20 * TileMap.TileSize;

        Step(60);

        Assert.Equal(expected: 100, actual: orc.BoxLeft);
        Assert.Equal(expected: FloorTop, actual: orc.BoxBottom);
    }

    [Fact]
    public void TheOrcsIdleAnimationAdvancesWithEachStep()
    {
        var orc = _provider.GetRequiredService<Orc>();
        var animations = new Dictionary<string, IReadOnlyList<IReadOnlyList<SpriteFrame>>>
        {
            [EnemyAnimations.Idle] = [[
                new SpriteFrame(
                    Region: new PixelRect(X: 0, Y: 0, Width: 4, Height: 4),
                    Hitbox: new PixelRect(X: 0, Y: 0, Width: 4, Height: 4),
                    Origin: new PixelPoint(X: 0, Y: 0)
                ),
                new SpriteFrame(
                    Region: new PixelRect(X: 4, Y: 0, Width: 4, Height: 4),
                    Hitbox: new PixelRect(X: 0, Y: 0, Width: 4, Height: 4),
                    Origin: new PixelPoint(X: 0, Y: 0)
                )
            ]],
        };
        orc.Sprite.Sheets = [new SpriteSheet(animations)];
        orc.Sprite.Animation = EnemyAnimations.Idle;

        Step(SpriteSheet.DefaultFrameDuration + 1);

        Assert.Equal(expected: 1, actual: orc.Sprite.Frame);
    }

    [Fact]
    public void ASpawnedPlayerStandsWhereTheMapPutsThem()
    {
        // Outside the level is solid, so the 24 px player needs the empty row above its spawn tile.
        _provider.GetRequiredService<ParseLevelMap>().Execute(".\nP\n.\n#");
        _provider.GetRequiredService<SpawnActors>().Execute();

        Step(60);

        Assert.Equal(expected: 3 * TileMap.TileSize, actual: _player.BoxBottom);
        Assert.True(_player.Collision.IsGrounded);
    }

    [Fact]
    public void AHeroStandsWithItsBoxOnTheFloorAndItsOriginWhereTheSpriteSaysBelowIt()
    {
        // The hero sheet's hitbox ends 2 px above its origin (the frame's bottom-middle).
        _player.RightFacingBoxOffset = new PixelPoint(X: -6, Y: -26);
        _player.BoxTop = FloorTop - _player.Height - 10;

        Step(60);

        Assert.True(_player.Collision.IsGrounded);
        Assert.Equal(expected: FloorTop, actual: _player.BoxBottom);
        Assert.Equal(expected: FloorTop + 2, actual: _player.Position.Y);
    }

    [Fact]
    public void WalkingIntoTheOrcPushesItWithoutOverlapping()
    {
        var orc = StandOrcAt(100);
        _input.RightHeld = true;

        for (var i = 0; i < 90; i++)
        {
            Step();
            AssertNoOverlap(orc);
        }

        Assert.True(orc.BoxLeft > 100);
    }

    [Fact]
    public void ThePlayerCanStandOnTheOrcAndJumpOff()
    {
        var orc = StandOrcAt(100);
        _player.BoxLeft = orc.BoxLeft + 4;
        _player.BoxTop = orc.BoxTop - _player.Height - 20;

        for (var i = 0; i < 60; i++)
        {
            Step();
            AssertNoOverlap(orc);
        }

        Assert.Equal(expected: orc.BoxTop, actual: _player.BoxBottom);
        Assert.True(_player.Collision.IsGrounded);

        _input.JumpPressed = true;
        _input.JumpHeld = true;
        Step(10);

        Assert.True(_player.BoxBottom < orc.BoxTop - 8);
    }

    private void AssertNoOverlap(Orc orc) => Assert.False(
        condition: _player.BoxLeft < orc.BoxRight && orc.BoxLeft < _player.BoxRight
        && _player.BoxTop < orc.BoxBottom && orc.BoxTop < _player.BoxBottom,
        userMessage: $"player ({_player.BoxLeft},{_player.BoxTop}) overlaps orc ({orc.BoxLeft},{orc.BoxTop})"
    );

    private ActorSprite LoadSprite()
    {
        var sprite = _provider.GetRequiredService<ActorSprite>();
        sprite.Sheets = [TestSpriteSheets.IdleAndWalk(4)];
        sprite.Animation = PlayerAnimations.Idle;
        return sprite;
    }

    [Fact]
    public void ThePlayersIdleAnimationAdvancesWhileTheyStandStill()
    {
        var sprite = LoadSprite();

        Step(SpriteSheet.DefaultFrameDuration);
        Assert.Equal(expected: 0, actual: sprite.Frame);

        Step(1);
        Assert.Equal(expected: (PlayerAnimations.Idle, 1), actual: (sprite.Animation, sprite.Frame));
    }

    [Fact]
    public void ThePlayerWalksWhileADirectionIsHeldAndIdlesOnRelease()
    {
        var sprite = LoadSprite();

        _input.RightHeld = true;
        Step(SpriteSheet.DefaultFrameDuration + 1);
        Assert.Equal(expected: (PlayerAnimations.Walk, 1), actual: (sprite.Animation, sprite.Frame));

        _input.RightHeld = false;
        Step(1);
        Assert.Equal(expected: PlayerAnimations.Walk, actual: sprite.Animation); // still sliding to a stop

        Step(5);
        Assert.Equal(expected: (PlayerAnimations.Idle, 0), actual: (sprite.Animation, sprite.Frame));
    }

    [Fact]
    public void APlayerPushingIntoAWallNeverBuildsUpSpeed()
    {
        Solid(x: 5, y: 9);
        _player.BoxLeft = 5 * TileMap.TileSize - _player.Width;
        _input.RightHeld = true;

        for (var i = 0; i < 30; i++)
        {
            Step();
            Assert.Equal(expected: 0, actual: _player.Velocity.X);
        }
    }

    [Fact]
    public void APlayerPushingIntoAWallIdles()
    {
        var sprite = LoadSprite();
        Solid(x: 5, y: 9);
        _input.RightHeld = true;

        Step(60);

        Assert.Equal(expected: PlayerAnimations.Idle, actual: sprite.Animation);
    }
}
