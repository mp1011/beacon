namespace Beacon.Core.Tests.Commands.Behavior;

public class ParseOrcStatsTests
{
    private const string Stamina = """{ "maxStamina": 70, "recoveryPerSecond": 12, "costs": { "attack": 25 } }""";

    private const string Tuning =
        """ "moveSpeed": 100, "aggroRangeX": 90, "aggroRangeY": 30, "attackDistance": 20, "swingCooldownSteps": 9, "painChance": 0.5 """;

    private readonly Orc _orc = new();

    private void Parse(string json) => new ParseOrcStats(new ParseEnemyStamina()).Execute(orc: _orc, json);

    [Fact]
    public void SetsHitpointsDamageAndStamina()
    {
        Parse($$"""{ "hitpoints": 30, "damageStrength": 3, {{Tuning}}, "stamina": {{Stamina}} }""");

        Assert.Equal(
            expected: (30, 30, 3, 70, 12),
            actual: (_orc.MaxHealth, _orc.Health, _orc.DamageStrength, _orc.MaxStamina, _orc.StaminaRecoveryPerSecond)
        );
        Assert.Equal(expected: new Dictionary<string, int> { [EnemyActions.Attack] = 25 }, actual: _orc.StaminaCosts);
    }

    [Fact]
    public void SetsTheTuning()
    {
        Parse($$"""{ "hitpoints": 30, "damageStrength": 3, {{Tuning}}, "stamina": {{Stamina}} }""");

        Assert.Equal(
            expected: (100, 90, 30, 20, 9, 0.5),
            actual: (_orc.MoveSpeed, _orc.AggroRangeX, _orc.AggroRangeY, _orc.AttackDistance, _orc.SwingCooldownSteps, _orc.PainChance)
        );
    }

    [Theory]
    [InlineData("\"moveSpeed\": 0")]
    [InlineData("\"aggroRangeX\": -1")]
    [InlineData("\"swingCooldownSteps\": -1")]
    [InlineData("\"painChance\": 1.5")]
    public void RejectsBadTuning(string override_)
    {
        var name = override_[..override_.IndexOf(':')];
        var tuning = string.Join(
            separator: ", ",
            values: Tuning.Split(",").Select(part => part.Trim()).Select(part => part.StartsWith(name) ? override_ : part)
        );

        Assert.Throws<FormatException>(() => Parse($$"""{ "hitpoints": 30, "damageStrength": 3, {{tuning}}, "stamina": {{Stamina}} }"""));
    }

    [Fact]
    public void APlayerHitReducesTheConfiguredOrcAndItDiesAtZero()
    {
        var player = new Player();
        Parse($$"""{ "hitpoints": {{player.DamageStrength * 2}}, "damageStrength": 3, {{Tuning}}, "stamina": {{Stamina}} }""");

        _orc.ChangeHealth(-player.DamageStrength);
        Assert.False(_orc.IsDead());
        Assert.Equal(expected: player.DamageStrength, actual: _orc.Health);

        _orc.ChangeHealth(-player.DamageStrength);
        Assert.True(_orc.IsDead());
    }

    [Theory]
    [InlineData("""{ "hitpoints": 0, "damageStrength": 3, TUNING, "stamina": STAMINA }""")]
    [InlineData("""{ "hitpoints": 30, "damageStrength": -1, TUNING, "stamina": STAMINA }""")]
    public void RejectsBadHitpointsAndDamage(string json)
    {
        var filled = json.Replace(oldValue: "STAMINA", newValue: Stamina).Replace(oldValue: "TUNING", newValue: Tuning);

        Assert.Throws<FormatException>(() => Parse(filled));
    }
}
