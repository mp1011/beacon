namespace Beacon.Core.Tests.Behaviors;

public class HoverBehaviorTests
{
    private const int HomeX = 200;
    private const int HomeY = 100;

    private readonly JawBat _jawBat = new() { HomePosition = new PixelPoint(X: HomeX, Y: HomeY) };
    private readonly HoverBehavior _hover = new();

    public HoverBehaviorTests()
    {
        _jawBat.Position.X = HomeX;
        _jawBat.Position.Y = HomeY;
        _hover.OnStateEnter(_jawBat);
    }

    private void UpdateAt(int x)
    {
        _jawBat.Position.X = x;
        _hover.OnStateUpdate(_jawBat);
    }

    [Fact]
    public void StartsFlyingAndDriftingToOneSideOfHome()
    {
        Assert.Equal(expected: EnemyAnimations.Flying, actual: _jawBat.Sprite.Animation);
        Assert.Equal(
            expected: new PixelPoint(X: HomeX + JawBatTuning.DriftRange, Y: HomeY),
            actual: _jawBat.TargetPosition
        );
        Assert.Equal(expected: (JawBatTuning.DriftSpeed, false), actual: (_jawBat.Velocity.X, _jawBat.FacingLeft));
    }

    [Fact]
    public void TurnsBackAtEachEndOfItsRange()
    {
        UpdateAt(HomeX + JawBatTuning.DriftRange);

        Assert.Equal(expected: HomeX - JawBatTuning.DriftRange, actual: _jawBat.TargetPosition.X);
        Assert.Equal(expected: (-JawBatTuning.DriftSpeed, true), actual: (_jawBat.Velocity.X, _jawBat.FacingLeft));

        UpdateAt(HomeX - JawBatTuning.DriftRange);

        Assert.Equal(expected: HomeX + JawBatTuning.DriftRange, actual: _jawBat.TargetPosition.X);
        Assert.Equal(expected: (JawBatTuning.DriftSpeed, false), actual: (_jawBat.Velocity.X, _jawBat.FacingLeft));
    }

    [Fact]
    public void TurnsBackWhenSomethingStopsIt()
    {
        _jawBat.Velocity.X = 0;

        UpdateAt(HomeX);

        Assert.Equal(expected: (-JawBatTuning.DriftSpeed, true), actual: (_jawBat.Velocity.X, _jawBat.FacingLeft));
    }
}
