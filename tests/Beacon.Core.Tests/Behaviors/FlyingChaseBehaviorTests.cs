namespace Beacon.Core.Tests.Behaviors;

public class FlyingChaseBehaviorTests
{
    private const int PlayerX = 300;
    private const int Distance = 4 * JawBatTuning.OffsetBesidePlayer;

    private readonly Player _player = new();
    private readonly JawBat _jawBat = new();
    private readonly FlyingChaseBehavior _chase;

    public FlyingChaseBehaviorTests()
    {
        _player.Position.X = PlayerX;
        _chase = new FlyingChaseBehavior(new SensePlayer(_player), new TargetBesidePlayer(_player), new FlapWings());
    }

    [Theory]
    [InlineData(1)]
    [InlineData(-1)]
    public void FliesTowardsThePlayerFacingThem(int side)
    {
        _jawBat.Position.X = PlayerX + side * Distance;

        _chase.OnStateEnter(_jawBat);

        Assert.Equal(expected: EnemyAnimations.Flying, actual: _jawBat.Sprite.Animation);
        Assert.Equal(expected: -side * JawBatTuning.ChasingSpeed, actual: _jawBat.Velocity.X);
        Assert.Equal(expected: side > 0, actual: _jawBat.FacingLeft);
    }

    [Fact]
    public void AimsAgainEveryStepStoppingOnItsTargetAndTurningWithThePlayer()
    {
        _jawBat.Position.X = PlayerX + Distance;
        _chase.OnStateEnter(_jawBat);
        _player.Position.X = PlayerX + Distance + 1;

        _chase.OnStateUpdate(_jawBat);

        Assert.Equal(expected: _player.Position.X - 1, actual: _jawBat.TargetPosition.X);
        Assert.Equal(expected: 0, actual: _jawBat.Velocity.X);
        Assert.False(_jawBat.FacingLeft);
    }

    [Fact]
    public void FlapsOnTheStepItEntersAndOnEveryStepAfter()
    {
        var jawBat = OnTheFlapFrame();

        _chase.OnStateEnter(jawBat);
        var onEntry = jawBat.Velocity.Y;
        jawBat.Velocity.Y = 0;
        jawBat.HasFlapped = false;
        _chase.OnStateUpdate(jawBat);

        Assert.Equal(expected: (-jawBat.FlapBoost, -jawBat.FlapBoost), actual: (onEntry, jawBat.Velocity.Y));
    }

    private static JawBat OnTheFlapFrame() => new()
    {
        Sprite = { Sheets = [TestSpriteSheets.Flying()], Animation = EnemyAnimations.Flying, Frame = JawBat.FlapFrame },
    };
}
