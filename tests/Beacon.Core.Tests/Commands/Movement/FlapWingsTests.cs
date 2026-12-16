namespace Beacon.Core.Tests.Commands.Movement;

public class FlapWingsTests
{
    private const int TargetY = 500;

    private readonly JawBat _jawBat = new() { TargetPosition = new PixelPoint(X: 0, Y: TargetY) };
    private readonly FlapWings _flap = new();

    public FlapWingsTests()
    {
        _jawBat.Sprite.Sheets = [TestSpriteSheets.Flying()];
        _jawBat.Sprite.Animation = EnemyAnimations.Flying;
        _jawBat.Position.Y = TargetY;
    }

    private int VelocityAfterAStepFrom(int velocity)
    {
        _jawBat.Velocity.Y = velocity;
        _flap.Execute(_jawBat);
        return _jawBat.Velocity.Y;
    }

    private int DurationAt(int y)
    {
        _jawBat.Position.Y = y;
        _flap.Execute(_jawBat);
        return _jawBat.Sprite.FrameDuration;
    }

    [Theory]
    [InlineData(300)]
    [InlineData(-900)]
    public void ReachingTheFlapFrameSetsTheUpwardSpeedOnce(int fallingOrRising)
    {
        _jawBat.Sprite.Frame = JawBat.FlapFrame;

        Assert.Equal(expected: -JawBatTuning.FlapBoost, actual: VelocityAfterAStepFrom(fallingOrRising));
        Assert.Equal(expected: 0, actual: VelocityAfterAStepFrom(0));
        Assert.Equal(expected: 0, actual: VelocityAfterAStepFrom(0));
    }

    [Fact]
    public void AFlapSpendsItsStamina()
    {
        _jawBat.StaminaCosts[EnemyActions.Flap] = 3;
        _jawBat.Stamina = 10;
        _jawBat.Sprite.Frame = JawBat.FlapFrame;

        VelocityAfterAStepFrom(0);

        Assert.Equal(expected: 7, actual: _jawBat.Stamina);
    }

    [Fact]
    public void AFlapItCannotPayForGivesNoBoost()
    {
        _jawBat.StaminaCosts[EnemyActions.Flap] = 3;
        _jawBat.Stamina = 2;
        _jawBat.Sprite.Frame = JawBat.FlapFrame;

        Assert.Equal(expected: 0, actual: VelocityAfterAStepFrom(0));
        Assert.Equal(expected: 2, actual: _jawBat.Stamina);
    }

    [Fact]
    public void ALoopingAnimationBoostsOnceEachTimeAround()
    {
        var advance = new AdvanceActorAnimation(_jawBat.Sprite);
        var boosts = 0;
        for (var step = 0; step < 3 * 4 * JawBatTuning.HoverFlapDuration; step++)
        {
            advance.Execute();
            boosts += VelocityAfterAStepFrom(0) == 0 ? 0 : 1;
        }

        Assert.Equal(expected: 3, actual: boosts);
    }

    [Fact]
    public void OtherFramesDoNotBoost()
    {
        _jawBat.Sprite.Frame = JawBat.FlapFrame - 1;

        Assert.Equal(expected: 100, actual: VelocityAfterAStepFrom(100));
    }

    [Fact]
    public void FlapsAtTheHoverRateLevelWithItsTarget() =>
        Assert.Equal(expected: JawBatTuning.HoverFlapDuration, actual: DurationAt(TargetY));

    [Fact]
    public void FlapsFasterBelowItsTargetThanAbove()
    {
        var below = DurationAt(TargetY + JawBatTuning.PixelsPerFlapStep);
        var above = DurationAt(TargetY - JawBatTuning.PixelsPerFlapStep);

        Assert.True(condition: below < above, userMessage: $"below {below}, above {above}");
    }

    [Fact]
    public void KeepsTheFlapRateWithinItsLimits()
    {
        Assert.Equal(expected: JawBatTuning.MinFlapDuration, actual: DurationAt(TargetY + 1000));
        Assert.Equal(expected: JawBatTuning.MaxFlapDuration, actual: DurationAt(TargetY - 1000));
    }
}
