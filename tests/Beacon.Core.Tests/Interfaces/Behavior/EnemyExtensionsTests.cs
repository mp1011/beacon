namespace Beacon.Core.Tests.Interfaces.Behavior;

public class EnemyExtensionsTests
{
    [Fact]
    public void ANewAnimationDropsTheOverriddenDuration()
    {
        var enemy = new JawBat { Sprite = { FrameDurationOverride = 2 } };

        enemy.Play(EnemyAnimations.Hurt);

        Assert.Null(enemy.Sprite.FrameDurationOverride);
    }
}
