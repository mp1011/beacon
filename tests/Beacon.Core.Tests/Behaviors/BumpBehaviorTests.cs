namespace Beacon.Core.Tests.Behaviors;

public class BumpBehaviorTests
{
    private readonly JawBat _jawBat = new()
    {
        Velocity = { X = JawBatTuning.BitingSpeed },
        Sprite = { Animation = EnemyAnimations.Attack, HoldFrame = JawBat.BiteHoldFrame },
    };

    [Fact]
    public void PlaysHurtOnceAndBouncesStraightUp()
    {
        new BumpBehavior().OnStateEnter(_jawBat);

        Assert.Equal(expected: EnemyAnimations.Hurt, actual: _jawBat.Sprite.Animation);
        Assert.False(_jawBat.Sprite.Loops);
        Assert.Null(_jawBat.Sprite.HoldFrame);
        Assert.Equal(expected: -JawBatTuning.BumpBounce, actual: _jawBat.Velocity.Y);
        Assert.Equal(expected: 0, actual: _jawBat.Velocity.X);
    }

    [Fact]
    public void DealsNoDamageAndShowsNoFlash()
    {
        var bump = new BumpBehavior();

        bump.OnStateEnter(_jawBat);
        bump.OnStateUpdate(_jawBat);

        Assert.Equal(expected: _jawBat.MaxHealth, actual: _jawBat.Health);
        Assert.Equal(expected: 0, actual: _jawBat.Sprite.HurtFlashStepsLeft);
    }
}
