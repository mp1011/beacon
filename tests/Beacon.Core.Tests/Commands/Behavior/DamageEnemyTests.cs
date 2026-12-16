namespace Beacon.Core.Tests.Commands.Behavior;

public class DamageEnemyTests
{
    private const int Health = 100;

    private readonly Orc _orc = new() { MaxHealth = Health, Health = Health };

    [Theory]
    [InlineData(2f, 5, 10)]
    [InlineData(1f, 5, 5)]
    [InlineData(0.5f, 5, 3)] // halves round away from zero
    [InlineData(0.5f, 1, 1)]
    [InlineData(0.75f, 3, 2)]
    [InlineData(0.25f, 1, 0)]
    [InlineData(0f, 5, 0)]
    public void DeductsTheScaledDamageRoundedToTheNearestHitpoint(float multiplier, int damage, int deducted)
    {
        TestDamage.Scaled(multiplier).Execute(enemy: _orc, baseDamage: damage);

        Assert.Equal(expected: Health - deducted, actual: _orc.Health);
    }

    [Fact]
    public void WithoutBandsTheDamageIsUnscaled()
    {
        TestDamage.Unscaled().Execute(enemy: _orc, baseDamage: 5);

        Assert.Equal(expected: Health - 5, actual: _orc.Health);
    }
}
