namespace Beacon.Core.Tests.Commands.Behavior;

public class ParseEnemyStaminaTests
{
    private readonly Orc _orc = new();

    private void Parse(string json) => new ParseEnemyStamina().Execute(enemy: _orc, json);

    [Fact]
    public void SetsTheMaximumRecoveryAndCostsAndFillsTheEnemyUp()
    {
        _orc.StaminaCosts["stale"] = 3;

        Parse("""{ "maxStamina": 70, "recoveryPerSecond": 12, "costs": { "attack": 25 } }""");

        Assert.Equal(
            expected: (70, 12, 70, 70),
            actual: (_orc.MaxStamina, _orc.StaminaRecoveryPerSecond, _orc.Stamina, _orc.StaminaLimit)
        );
        Assert.Equal(expected: new Dictionary<string, int> { [EnemyActions.Attack] = 25 }, actual: _orc.StaminaCosts);
    }

    [Theory]
    [InlineData("""{ "maxStamina": -1, "recoveryPerSecond": 12, "costs": {} }""")]
    [InlineData("""{ "maxStamina": 70, "recoveryPerSecond": -1, "costs": {} }""")]
    [InlineData("""{ "maxStamina": 70, "recoveryPerSecond": 12, "costs": { "attack": -1 } }""")]
    [InlineData("""{ "maxStamina": 70, "recoveryPerSecond": 12, "costs": { "atack": 25 } }""")]
    public void RejectsNegativeNumbersAndUnknownActions(string json)
    {
        Assert.Throws<FormatException>(() => Parse(json));
    }
}
