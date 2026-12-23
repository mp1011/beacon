namespace Beacon.Core.Tests.Integration;

/// <summary>How the player's walking, turning and jumping play out over fixed steps.</summary>
public sealed class PlayerControlStepTests : StepSimulationFixture
{
    [Fact]
    public void AJumpReachesTheConfiguredHeightAndLandsAgain()
    {
        Step();
        var startY = _player.BoxTop;
        _input.JumpPressed = true;
        _input.JumpHeld = true;

        var apex = startY;
        for (var i = 0; i < 120; i++)
        {
            Step();
            apex = Math.Min(apex, _player.BoxTop);
        }

        Assert.Equal(expected: _player.JumpHeight, actual: startY - apex);
        Assert.Equal(expected: startY, actual: _player.BoxTop);
        Assert.True(_player.Collision.IsGrounded);
    }

    [Fact]
    public void PressingJumpHighInTheAirNeitherJumpsNorIsRememberedForLanding()
    {
        _player.BoxTop = FloorTop - _player.Height - 40;
        _input.JumpPressed = true;
        _input.JumpHeld = true;

        for (var i = 0; i < 60; i++)
        {
            Step();
            Assert.True(_player.Velocity.Y >= 0);
        }

        Assert.True(_player.Collision.IsGrounded);
    }

    [Fact]
    public void PressingJumpJustBeforeLandingJumpsOnLanding()
    {
        _player.BoxTop = FloorTop - _player.Height - 4;
        _input.JumpPressed = true;
        _input.JumpHeld = true;

        var jumped = false;
        for (var i = 0; i < 20; i++)
        {
            Step();
            jumped |= _player.Velocity.Y < 0;
        }

        Assert.True(jumped);
    }

    [Fact]
    public void ATappedJumpIsLowerThanAHeldOneButStillClearsATile()
    {
        Step();
        var startY = _player.BoxTop;
        _input.JumpPressed = true;

        var apex = startY;
        for (var i = 0; i < 60; i++)
        {
            Step();
            apex = Math.Min(apex, _player.BoxTop);
        }

        Assert.InRange(actual: startY - apex, low: TileMap.TileSize, high: _player.JumpHeight / 2);
        Assert.Equal(expected: startY, actual: _player.BoxTop);
    }

    [Fact]
    public void JumpingJustAfterWalkingOffALedgeRisesFromThere()
    {
        _player.BoxLeft = 20 * TileMap.TileSize - 1; // one pixel still over the last floor tile
        Step();
        _input.RightHeld = true;
        for (var i = 0; i < 30 && _player.Collision.IsGrounded; i++)
        {
            Step();
        }

        Assert.False(_player.Collision.IsGrounded);
        _input.JumpPressed = true;
        _input.JumpHeld = true;

        Step();

        Assert.True(_player.Velocity.Y < 0);
    }

    [Fact]
    public void ReversingTurnsThePlayerAtOnceWhileTheyAreStillSliding()
    {
        _input.RightHeld = true;
        Step(30);
        _input.RightHeld = false;
        _input.LeftHeld = true;

        Step();

        Assert.True(_player.FacingLeft);
        Assert.True(_player.Velocity.X > 0);
    }

    [Fact]
    public void HoldingDownStopsThePlayerAndStillLetsThemTurn()
    {
        _input.RightHeld = true;
        Step(30);
        _input.DownHeld = true;
        var crouched = _player.BoxLeft;
        Step(10);
        _input.RightHeld = false;
        _input.LeftHeld = true;

        Step(10);

        Assert.True(_player.FacingLeft);
        Assert.Equal(expected: crouched, actual: _player.BoxLeft);

        _input.DownHeld = false;
        Step(10);
        Assert.True(_player.BoxLeft < crouched);
    }

    [Fact]
    public void ReversingAtSpeedPlaysTheWholeTurnThenWalks()
    {
        var sprite = _provider.GetRequiredService<ActorSprite>();
        sprite.Sheets = [TestSpriteSheets.Turning(4)];
        _input.RightHeld = true;
        Step(30);
        _input.RightHeld = false;
        _input.LeftHeld = true;

        for (var i = 0; i < 4 * SpriteSheet.DefaultFrameDuration; i++)
        {
            Step();
            Assert.Equal(
                expected: (PlayerAnimations.Turn, (bool?)false),
                actual: (sprite.Animation, sprite.MirrorOverride)
            );
        }

        Step();
        Assert.Equal(expected: (PlayerAnimations.Walk, (bool?)null), actual: (sprite.Animation, sprite.MirrorOverride));
    }

    [Fact]
    public void ATurnOfOneStepFramesShowsEveryFrameOnce()
    {
        var turning = TestSpriteSheets.Turning(4);
        var sprite = _provider.GetRequiredService<ActorSprite>();
        sprite.Sheets = [new SpriteSheet(
            turning.Animations,
            animationDurations: new Dictionary<string, int> { [PlayerAnimations.Turn] = 1 }
        )];
        Step(30);
        _input.LeftHeld = true;

        var shown = new List<(string, int)>();
        for (var i = 0; i < 5; i++)
        {
            Step();
            shown.Add((sprite.Animation, sprite.Frame));
        }

        var turn = PlayerAnimations.Turn;
        Assert.Equal(expected: [(turn, 0), (turn, 1), (turn, 2), (turn, 3), (PlayerAnimations.Walk, 0)], actual: shown);
    }

    [Fact]
    public void ReversingFromLeftToRightPlaysTheWholeTurnMirrored()
    {
        var sprite = _provider.GetRequiredService<ActorSprite>();
        sprite.Sheets = [TestSpriteSheets.Turning(4)];
        _player.BoxLeft = 200;
        _input.LeftHeld = true;
        Step(20);
        _input.LeftHeld = false;
        _input.RightHeld = true;

        for (var i = 0; i < 4 * SpriteSheet.DefaultFrameDuration; i++)
        {
            Step();
            Assert.Equal(
                expected: (PlayerAnimations.Turn, (bool?)true),
                actual: (sprite.Animation, sprite.MirrorOverride)
            );
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ChangingDirectionFromAStandstillPlaysTheTurn(bool crouching)
    {
        var sprite = _provider.GetRequiredService<ActorSprite>();
        sprite.Sheets = [TestSpriteSheets.Turning(4)];
        _input.DownHeld = crouching;
        Step(30);
        _input.LeftHeld = true;

        Step();

        Assert.Equal(
            expected: (PlayerAnimations.Turn, (bool?)false),
            actual: (sprite.Animation, sprite.MirrorOverride)
        );
    }

    [Fact]
    public void ReleasingTheDirectionSlidesToAStop()
    {
        _input.RightHeld = true;
        Step(30);
        _input.RightHeld = false;
        var released = _player.BoxLeft;

        Step(30);

        Assert.Equal(expected: 0, actual: _player.Velocity.X);
        Assert.InRange(actual: _player.BoxLeft - released, low: 1, high: TileMap.TileSize);
    }

    [Fact]
    public void AttackingOnTheGroundBrakesARunningPlayerUntilTheSwingEnds()
    {
        var sprite = RunRightAndSwing();
        var start = _player.BoxLeft;

        Step(_player.MoveSpeed / _player.Deceleration + 1);
        Assert.Equal(expected: (PlayerAnimations.Attack, 0), actual: (sprite.Animation, _player.Velocity.X));
        Assert.True(condition: _player.BoxLeft > start, userMessage: "it stopped dead instead of braking");

        var stopped = _player.BoxLeft;
        while (sprite.Animation == PlayerAnimations.Attack)
        {
            Assert.Equal(expected: stopped, actual: _player.BoxLeft);
            Step();
        }

        Step(10);
        Assert.True(_player.Velocity.X > 0);
    }

    [Fact]
    public void AttackingInTheAirDoesNotBrakeEvenOnLandingMidSwing()
    {
        _player.BoxTop = FloorTop - _player.Height - 40;
        var sprite = RunRightAndSwing(runFor: 10);
        Assert.False(_player.Collision.IsGrounded);

        var landed = false;
        while (sprite.Animation == PlayerAnimations.Attack)
        {
            Assert.Equal(expected: _player.MoveSpeed, actual: _player.Velocity.X);
            landed |= _player.Collision.IsGrounded;
            Step();
        }

        Assert.True(condition: landed, userMessage: "the swing ended in the air");
    }

    [Fact]
    public void ThePlayerCanJumpAndSteerOutOfAGroundSwing()
    {
        var sprite = RunRightAndSwing();
        Step(6);
        _input.JumpPressed = true;
        _input.JumpHeld = true;

        Step(5);

        Assert.Equal(expected: PlayerAnimations.Attack, actual: sprite.Animation);
        Assert.False(_player.Collision.IsGrounded);
        Assert.True(_player.Velocity.X > 0);
    }

    /// <summary>Runs right for a while, then starts a swing with right still held. Returns the player's sprite.</summary>
    private ActorSprite RunRightAndSwing(int runFor = 30)
    {
        var sprite = _provider.GetRequiredService<ActorSprite>();
        sprite.Sheets = [TestSpriteSheets.Swinging()];
        _input.RightHeld = true;
        Step(runFor);
        _input.AttackPressed = true;
        Step();
        Assert.Equal(expected: PlayerAnimations.Attack, actual: sprite.Animation);
        return sprite;
    }

    [Fact]
    public void AJumpClimbsAFourTileStepWhileAcceleratingIntoIt()
    {
        for (var y = 6; y < 10; y++)
        {
            Solid(x: 4, y);
            Solid(x: 5, y);
        }

        _player.BoxLeft = 4 * TileMap.TileSize - _player.Width;
        Step();
        _input.RightHeld = true;
        _input.JumpPressed = true;
        _input.JumpHeld = true;

        var stoodOnTop = false;
        for (var i = 0; i < 60; i++)
        {
            Step();
            stoodOnTop |= _player.Collision.IsGrounded && _player.BoxBottom == 6 * TileMap.TileSize;
        }

        Assert.True(stoodOnTop);
    }

    [Fact]
    public void AJumpUnderACeilingStopsAtItAndFallsBack()
    {
        Solid(x: 2, y: 7); // bottom edge at 128, 8 px above the standing player's head
        Solid(x: 3, y: 7);
        Step();
        _input.JumpPressed = true;

        var apex = _player.BoxTop;
        for (var i = 0; i < 10; i++)
        {
            Step();
            apex = Math.Min(apex, _player.BoxTop);
        }

        Assert.Equal(expected: 8 * TileMap.TileSize, actual: apex);
        Assert.True(_player.Velocity.Y > 0 || _player.Collision.IsGrounded);

        Step(30);
        Assert.Equal(expected: FloorTop, actual: _player.BoxBottom);
    }

    [Fact]
    public void PressingTowardAWallBehindTurnsThePlayerWithoutMovingThem()
    {
        Solid(x: 1, y: 9);
        _player.BoxLeft = 2 * TileMap.TileSize;
        _input.LeftHeld = true;

        Step();

        Assert.True(_player.FacingLeft);
        Assert.Equal(expected: 2 * TileMap.TileSize, actual: _player.BoxLeft);
    }
}
