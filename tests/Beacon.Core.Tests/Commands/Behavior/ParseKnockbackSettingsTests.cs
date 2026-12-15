namespace Beacon.Core.Tests.Commands.Behavior;

public class ParseKnockbackSettingsTests
{
    private readonly KnockbackSettings _settings = new();

    private void Parse(string json) => new ParseKnockbackSettings(_settings).Execute(json);

    [Fact]
    public void ReadsTheSpeedAndSteps()
    {
        Parse("""{ "speed": 120, "steps": 5 }""");

        Assert.Equal(expected: 120, actual: _settings.Speed);
        Assert.Equal(expected: 5, actual: _settings.Steps);
    }

    [Theory]
    [InlineData("""{ "speed": 0, "steps": 5 }""")]
    [InlineData("""{ "speed": 100, "steps": 0 }""")]
    public void RejectsASpeedOrStepsBelowOne(string json) => Assert.Throws<FormatException>(() => Parse(json));

    [Fact]
    public void TheEnemyIsKickedBackBySpeedForStepsThenStops()
    {
        Parse("""{ "speed": 200, "steps": 3 }""");
        var enemy = new Orc { PendingKnockbackDirection = 1 };
        var behavior = new KnockbackBehavior(_settings);

        behavior.OnStateEnter(enemy);
        Assert.Equal(expected: 200, actual: enemy.Velocity.X);
        Assert.Equal(expected: 3, actual: enemy.KnockbackStepsLeft);

        behavior.OnStateUpdate(enemy);
        behavior.OnStateUpdate(enemy);
        behavior.OnStateUpdate(enemy);

        Assert.Equal(expected: 0, actual: enemy.Velocity.X);
        Assert.Equal(expected: 0, actual: enemy.KnockbackStepsLeft);
    }
}
