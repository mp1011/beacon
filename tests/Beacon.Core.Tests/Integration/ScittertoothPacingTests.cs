namespace Beacon.Core.Tests.Integration;

/// <summary>A Scittertooth left alone on a platform, played out through the simulation.</summary>
public sealed class ScittertoothPacingTests
{
    private const int Acceleration = 6;
    private const int PlatformLeft = 0;
    private const int PlatformRight = 20 * TileMap.TileSize;
    private const int LowerFloorRow = 14;
    private const int FloorTop = 10 * TileMap.TileSize;
    private const int FiveMinutes = 5 * 60 * 60;

    /// <summary>The standard floor (columns 0 to 19), the player out of its way on a high ledge, and a Scittertooth.</summary>
    private sealed class Run : StepSimulationFixture
    {
        public Scittertooth Scittertooth { get; }

        public Run(int seed, float speedMultiplier = 1) : base(new Random(seed))
        {
            Solid(x: 1, y: 5);
            _player.BoxLeft = TileMap.TileSize;
            _player.BoxTop = 5 * TileMap.TileSize - _player.Height;
            _provider.GetRequiredService<DarkLevelBands>().Bands =
            [
                .. TestDarkLevels.Bands().Bands.Select(band => band with { SpeedMultiplier = speedMultiplier }),
            ];
            _provider.GetRequiredService<ParseKnockbackSettings>().Execute("""{ "speed": 1500, "steps": 20 }""");
            Scittertooth = _provider.AddScittertooth();
            Scittertooth.MoveSpeed = 150;
            Scittertooth.Acceleration = Acceleration;
            Scittertooth.StandStepsMin = 20;
            Scittertooth.StandStepsMax = 60;
            Scittertooth.PaceStepsMin = 60;
            Scittertooth.PaceStepsMax = 200;
            Scittertooth.BoxLeft = 10 * TileMap.TileSize;
            Scittertooth.BoxTop = TileMap.TileSize * 10 - Scittertooth.Height;
        }

        public new void Step(int count = 1) => base.Step(count);

        public void WallAt(int column) => Solid(x: column, y: 9);

        public void LowerFloor(int fromColumn, int toColumn)
        {
            for (var x = fromColumn; x < toColumn; x++)
            {
                Solid(x, y: LowerFloorRow);
            }
        }
    }

    public static IEnumerable<object[]> SeedsAndMultipliers() =>
        from seed in new[] { 1, 2, 3, 4, 5 }
        from multiplier in new[] { 0.5f, 1f, 1.25f, 2f }
        select new object[] { seed, multiplier };

    [Theory]
    [MemberData(nameof(SeedsAndMultipliers))]
    public void ItsFeetNeverLeaveThePlatformAtAnySpeed(int seed, float multiplier)
    {
        var run = new Run(seed, speedMultiplier: multiplier);
        var offPlatform = new List<int>();

        for (var i = 0; i < FiveMinutes; i++)
        {
            run.Step();
            var scittertooth = run.Scittertooth;
            if (!scittertooth.Collision.IsGrounded || scittertooth.BoxLeft < PlatformLeft || scittertooth.BoxRight > PlatformRight)
            {
                offPlatform.Add(i);
            }
        }

        Assert.Empty(offPlatform);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void ItStandsAndPacesBothWaysOverALongRun(int seed)
    {
        var run = new Run(seed);
        var (stood, wentLeft, wentRight) = (false, false, false);

        for (var i = 0; i < 60 * 60; i++)
        {
            run.Step();
            var (speed, animation) = (run.Scittertooth.Velocity.X, run.Scittertooth.Sprite.Animation);
            stood |= speed == 0 && animation == EnemyAnimations.Idle;
            wentLeft |= speed < 0 && animation == EnemyAnimations.Walk && run.Scittertooth.FacingLeft;
            wentRight |= speed > 0 && animation == EnemyAnimations.Walk && !run.Scittertooth.FacingLeft;
        }

        Assert.Equal(expected: (true, true, true), actual: (stood, wentLeft, wentRight));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void ItsSpeedChangesGraduallyAndNeverJumpsFromOneDirectionToTheOther(int seed)
    {
        var run = new Run(seed);
        var previous = 0;
        var jumps = new List<int>();

        for (var i = 0; i < FiveMinutes; i++)
        {
            run.Step();
            var speed = run.Scittertooth.Velocity.X;
            if (Math.Abs(speed - previous) > Acceleration || Math.Sign(speed) * Math.Sign(previous) < 0)
            {
                jumps.Add(i);
            }

            previous = speed;
        }

        Assert.Empty(jumps);
    }

    [Fact]
    public void BesideAWallItTurnsAndWalksAway()
    {
        var run = new Run(seed: 7);
        run.WallAt(column: 13);
        var wall = 13 * TileMap.TileSize;
        var (touched, awayAfterwards, pastTheWall) = (false, false, false);

        for (var i = 0; i < 20 * 60; i++)
        {
            run.Step();
            var right = run.Scittertooth.BoxRight;
            pastTheWall |= right > wall;
            touched |= right == wall;
            awayAfterwards |= touched && right < wall - TileMap.TileSize;
        }

        Assert.Equal(expected: (false, true, true), actual: (pastTheWall, touched, awayAfterwards));
    }

    [Fact]
    public void KnockedBackAtAnEdgeItFallsAndThenPacesOnTheGroundBelow()
    {
        var run = new Run(seed: 3);
        run.LowerFloor(fromColumn: 20, toColumn: 40);
        var scittertooth = run.Scittertooth;
        scittertooth.BoxLeft = PlatformRight - scittertooth.Width - 1;
        run.Step();

        scittertooth.PendingKnockbackDirection = 1;
        run.Step(60);
        var fell = scittertooth.BoxTop > FloorTop;
        var landedAt = scittertooth.BoxLeft;
        var moved = false;
        for (var i = 0; i < 20 * 60; i++)
        {
            run.Step();
            moved |= scittertooth.BoxLeft != landedAt;
        }

        Assert.Equal(expected: (true, true), actual: (fell, moved));
        Assert.Equal(expected: LowerFloorRow * TileMap.TileSize, actual: scittertooth.BoxBottom);
        Assert.InRange(actual: scittertooth.BoxLeft, low: PlatformRight, high: 40 * TileMap.TileSize);
    }
}
