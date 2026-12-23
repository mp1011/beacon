namespace Beacon.Core.Tests.Integration;

/// <summary>The real enemy machines, stepped in one Dark Level band that covers every tile.</summary>
public class DarkLevelSpeedAndSightTests
{
    private const int Speed = 200;
    private const int KnockbackSpeed = 300;

    private readonly Player _player = new();
    private readonly Orc _orc = new() { MoveSpeed = Speed };
    private readonly JawBat _jawBat = new() { ChasingSpeed = Speed, DriftSpeed = Speed };

    [Theory]
    [InlineData(0.5f, Speed / 2)]
    [InlineData(1, Speed)]
    [InlineData(2, Speed * 2)]
    public void AChasingOrcsSpeedIsScaled(float multiplier, int expected)
    {
        PlacePlayer(distance: _orc.AggroRangeX / 2);

        StepOrc(Band(speed: multiplier));

        Assert.Equal(expected, actual: _orc.Velocity.X);
    }

    [Theory]
    [InlineData(0.5f, Speed / 2)]
    [InlineData(2, Speed * 2)]
    public void AChasingJawBatsSpeedIsScaled(float multiplier, int expected)
    {
        _player.Position.X = _jawBat.AggroRangeX / 2;
        _player.Position.Y = _jawBat.HeightAbovePlayer;

        TestJawBatBehaviors.Build(_jawBat, _player, bands: Band(speed: multiplier)).Execute();

        Assert.Equal(expected, actual: _jawBat.Velocity.X);
    }

    [Theory]
    [InlineData(0.5f, Speed / 2)]
    [InlineData(2, Speed * 2)]
    public void ADriftingJawBatsSpeedIsScaled(float multiplier, int expected)
    {
        TestJawBatBehaviors.Build(_jawBat, bands: Band(speed: multiplier)).Execute();

        Assert.Equal(expected, actual: _jawBat.Velocity.X);
    }

    [Theory]
    [InlineData(0.5f, Speed / 2)]
    [InlineData(2, Speed * 2)]
    public void ABitingJawBatsSpeedIsScaled(float multiplier, int expected)
    {
        _jawBat.BitingSpeed = Speed;
        _jawBat.SpeedMultiplier = multiplier;
        _player.Position.X = _jawBat.BiteRange;

        new JawBatBiteBehavior(new SensePlayer(_player), _player).OnStateEnter(_jawBat);

        Assert.Equal(expected, actual: _jawBat.Velocity.X);
    }

    [Fact]
    public void KnockbackIsNotScaled()
    {
        var step = TestOrcBehaviors.Build(
            _orc,
            _player,
            TestTileMaps.Open(),
            bands: Band(speed: 2),
            new KnockbackSettings { Speed = KnockbackSpeed, Steps = 6 }
        );
        _orc.PendingKnockbackDirection = 1;

        step.Execute();

        Assert.Equal(expected: KnockbackSpeed, actual: _orc.Velocity.X);
    }

    /// <param name="percent">The player's distance, as a percentage of the orc's base aggro range.</param>
    [Theory]
    [InlineData(0.5f, 95, false)]
    [InlineData(1, 95, true)]
    [InlineData(2, 150, true)]
    [InlineData(1, 150, false)]
    public void AnOrcSensesThePlayerWithinItsScaledRange(float multiplier, int percent, bool chases)
    {
        PlacePlayer(distance: _orc.AggroRangeX * percent / 100);

        StepOrc(Band(sight: multiplier));

        Assert.Equal(expected: chases, actual: _orc.Velocity.X != 0);
    }

    [Theory]
    [InlineData(0.5f, false)]
    [InlineData(1, true)]
    public void TheVerticalRangeIsScaledToo(float multiplier, bool inSight)
    {
        _orc.SightMultiplier = multiplier;
        _player.Position.Y = -_orc.AggroRangeY;

        Assert.Equal(expected: inSight, actual: new SensePlayer(_player).Execute(_orc).InSight);
    }

    private static DarkLevelBands Band(float speed = 1, float sight = 1) => new()
    {
        Bands = [new(UpToDistance: null, StaminaLimit: 0, SpeedMultiplier: speed, SightMultiplier: sight)],
    };

    private void PlacePlayer(int distance) => _player.BoxLeft = _orc.BoxCentreX + distance - _player.Width / 2;

    private void StepOrc(DarkLevelBands bands) =>
        TestOrcBehaviors.Build(_orc, _player, TestTileMaps.Open(), bands).Execute();
}
