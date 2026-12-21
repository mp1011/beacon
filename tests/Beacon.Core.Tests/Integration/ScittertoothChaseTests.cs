namespace Beacon.Core.Tests.Integration;

/// <summary>A Scittertooth that comes after a player it can see, played out through the simulation.</summary>
public sealed class ScittertoothChaseTests : StepSimulationFixture
{
    private const int PlatformRight = 20 * TileMap.TileSize;
    private const int LowerFloorRow = 14;
    private const int VeryLong = 100_000;

    private readonly Scittertooth _scittertooth;

    public ScittertoothChaseTests() : base(new Random(1))
    {
        _provider.GetRequiredService<DarkLevelBands>().Bands = TestDarkLevels.Bands().Bands;
        _provider.GetRequiredService<ParseKnockbackSettings>().Execute("""{ "speed": 1500, "steps": 20 }""");
        _scittertooth = _provider.AddScittertooth();
        _scittertooth.MoveSpeed = 150;
        _scittertooth.Acceleration = 6;
        _scittertooth.SightRangeX = 160;
        _scittertooth.SightRangeY = 48;
        // Left alone it stands for good, so any walking is the chase.
        _scittertooth.StandStepsMin = VeryLong;
        _scittertooth.StandStepsMax = VeryLong;
        _scittertooth.BoxLeft = 12 * TileMap.TileSize;
        _scittertooth.BoxTop = FloorTop - _scittertooth.Height;
        _player.BoxLeft = 8 * TileMap.TileSize;
    }

    private void PlayerAt(int boxLeft) => _player.BoxLeft = boxLeft;

    private int Gap => Math.Abs(_player.BoxCentreX - _scittertooth.BoxCentreX);

    [Fact]
    public void ItApproachesAPlayerInSight()
    {
        Step(600);

        Assert.InRange(actual: Gap, low: 0, high: 20);
    }

    [Fact]
    public void ItStaysWhereItIsWhenThePlayerIsBeyondSight()
    {
        var start = _scittertooth.BoxLeft;
        PlayerAt(0);
        _scittertooth.SightRangeX = 20;

        Step(600);

        Assert.Equal(expected: start, actual: _scittertooth.BoxLeft);
    }

    [Fact]
    public void ItStopsChasingWhenThePlayerLeavesItsSight()
    {
        Step(30);
        var startedMoving = _scittertooth.Velocity.X != 0;
        _scittertooth.SightRangeX = 1;
        Step(60);
        var left = _scittertooth.BoxLeft;
        Step(300);

        Assert.True(startedMoving);
        Assert.Equal(expected: left, actual: _scittertooth.BoxLeft);
    }

    [Fact]
    public void ItOvershootsAPlayerWhoJumpsOverItAndTurnsThroughStandstill()
    {
        Step(120);
        var headingRight = _scittertooth.Velocity.X;
        _player.BoxLeft = 0;
        var speeds = new List<int> { headingRight };
        for (var i = 0; i < 120; i++)
        {
            Step();
            speeds.Add(_scittertooth.Velocity.X);
        }

        Assert.True(headingRight < 0 || speeds.Any(speed => speed != 0));
        Assert.All(
            collection: speeds.Zip(speeds.Skip(1)),
            action: pair => Assert.True(Math.Abs(pair.Second - pair.First) <= 6)
        );
        Assert.All(
            collection: speeds.Zip(speeds.Skip(1)),
            action: pair => Assert.False(pair.First * pair.Second < 0)
        );
        Assert.True(speeds[^1] < 0);
    }

    [Fact]
    public void ItWaitsAtALedgeFacingAPlayerItCannotReachAndGoesWhenTheyAreOnTheOtherSide()
    {
        for (var x = 24; x < 34; x++)
        {
            Solid(x, y: LowerFloorRow);
        }

        _scittertooth.SightRangeX = 400;
        _scittertooth.SightRangeY = 200;
        _player.BoxLeft = 26 * TileMap.TileSize;
        _player.BoxTop = LowerFloorRow * TileMap.TileSize - _player.Height;
        Step(300);
        var waitingAt = _scittertooth.BoxLeft;
        var steadyFor = new List<int>();
        for (var i = 0; i < 6 * 60; i++)
        {
            Step();
            steadyFor.Add(_scittertooth.BoxLeft);
        }

        Assert.All(
            collection: steadyFor,
            action: left => Assert.Equal(expected: waitingAt, actual: left)
        );
        Assert.InRange(actual: _scittertooth.BoxRight, low: PlatformRight - 8, high: PlatformRight);
        Assert.False(_scittertooth.FacingLeft);
        Assert.True(_scittertooth.Collision.IsGrounded);

        _player.BoxLeft = 2 * TileMap.TileSize;
        _player.BoxTop = FloorTop - _player.Height;
        Step(120);

        Assert.True(_scittertooth.BoxLeft < waitingAt - 20);
        Assert.True(_scittertooth.FacingLeft);
    }

    [Fact]
    public void SightCutToItsBiteRangeDoesNotChaseAPlayerJustOutsideIt()
    {
        _scittertooth.SightRangeX = 16;
        _scittertooth.SightRangeY = 4;
        PlayerAt(_scittertooth.BoxLeft - 40);
        var start = _scittertooth.BoxLeft;

        Step(300);

        Assert.Equal(expected: start, actual: _scittertooth.BoxLeft);
    }

    [Fact]
    public void ItStillSeesAPlayerStandingOnTheSameFloorWhenSightIsScaledDown()
    {
        _scittertooth.SightMultiplierByLevel[DarkLevelBands.MaxLevel] = 0.1f;
        _scittertooth.SightRangeX = 160;
        _scittertooth.SightRangeY = 48;
        PlayerAt(_scittertooth.BoxLeft - 10);

        Step(120);

        Assert.True(_scittertooth.BoxLeft < 12 * TileMap.TileSize);
    }
}
