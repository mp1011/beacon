namespace Beacon.Core.Tests.Interfaces.Combat;

public class HitpointsExtensionsTests
{
    [Theory]
    [InlineData(-3, 7)]
    [InlineData(-10, 0)]
    [InlineData(-50, 0)]
    [InlineData(5, 15)]
    [InlineData(50, 20)]
    public void ChangingHealthKeepsItFromZeroToTheMaximum(int change, int expected)
    {
        var actor = new PlayerVitals { Health = 10, MaxHealth = 20 };

        actor.ChangeHealth(change);

        Assert.Equal(expected, actual: actor.Health);
    }

    [Theory]
    [InlineData(0, true)]
    [InlineData(1, false)]
    public void AnActorWithNoHealthLeftIsDead(int health, bool dead)
    {
        var actor = new PlayerVitals { Health = health };

        Assert.Equal(expected: dead, actual: actor.IsDead());
    }
}
