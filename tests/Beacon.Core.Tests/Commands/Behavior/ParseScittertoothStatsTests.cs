namespace Beacon.Core.Tests.Commands.Behavior;

public class ParseScittertoothStatsTests
{
    private const string Stamina = """{ "maxStamina": 70, "recoveryPerSecond": 12, "costs": { "attack": 1 } }""";

    private readonly Scittertooth _scittertooth = new();

    private void Parse(string pacing) => new ParseScittertoothStats(new ParseEnemyStamina()).Execute(
        scittertooth: _scittertooth,
        json: $$"""
            { "hitpoints": 9, "biteDamage": 2, "fireballDamage": 3, "fireballSpeed": 5, "fireballMinDistance": 7, "fireballMaxDistance": 8, "fireballRangeY": 13, "fireballRise": 14, "fireballWindupSteps": 9, "fireballCooldownSteps": 10, "biteDistance": 24, "biteLungeSpeed": 12, "biteCooldownSteps": 30, "sightRangeX": 40, "sightRangeY": 20,
              {{pacing}}, "stamina": {{Stamina}} }
            """
    );

    [Fact]
    public void SetsTheBite()
    {
        Parse(ValidPacing);

        Assert.Equal(
            expected: (2, 24, 12, 30),
            actual: (
                _scittertooth.BiteDamage,
                _scittertooth.BiteDistance,
                _scittertooth.BiteLungeSpeed,
                _scittertooth.BiteCooldownSteps
            )
        );
    }

    [Fact]
    public void SetsWhereTheFireballGoes()
    {
        Parse(ValidPacing);

        Assert.Equal(expected: (13, 14), actual: (_scittertooth.FireballRangeY, _scittertooth.FireballRise));
    }

    [Fact]
    public void SetsThePacing()
    {
        Parse(""" "walkSpeed": 11, "acceleration": 3, "standStepsMin": 4, "standStepsMax": 5, "paceStepsMin": 6, "paceStepsMax": 7 """);

        Assert.Equal(
            expected: (11, 3, 4, 5, 6, 7),
            actual: (
                _scittertooth.MoveSpeed,
                _scittertooth.Acceleration,
                _scittertooth.StandStepsMin,
                _scittertooth.StandStepsMax,
                _scittertooth.PaceStepsMin,
                _scittertooth.PaceStepsMax
            )
        );
    }

    [Theory]
    [InlineData(""" "walkSpeed": 11, "acceleration": 0, "standStepsMin": 4, "standStepsMax": 5, "paceStepsMin": 6, "paceStepsMax": 7 """)]
    [InlineData(""" "walkSpeed": 11, "acceleration": 3, "standStepsMin": 4, "standStepsMax": 3, "paceStepsMin": 6, "paceStepsMax": 7 """)]
    [InlineData(""" "walkSpeed": 11, "acceleration": 3, "standStepsMin": 4, "standStepsMax": 5, "paceStepsMin": 6, "paceStepsMax": 5 """)]
    [InlineData(""" "walkSpeed": -1, "acceleration": 3, "standStepsMin": 4, "standStepsMax": 5, "paceStepsMin": 6, "paceStepsMax": 7 """)]
    public void RejectsBadPacing(string pacing) => Assert.Throws<FormatException>(() => Parse(pacing));

    private const string ValidPacing =
        """ "walkSpeed": 11, "acceleration": 3, "standStepsMin": 4, "standStepsMax": 5, "paceStepsMin": 6, "paceStepsMax": 7 """;

    private void ParseWith(string overrides) => new ParseScittertoothStats(new ParseEnemyStamina()).Execute(
        scittertooth: _scittertooth,
        json: $$"""
            { "hitpoints": 9, "biteDamage": 2, "fireballDamage": 3, "fireballSpeed": 5, "fireballMinDistance": 7, "fireballMaxDistance": 8, "fireballRangeY": 13, "fireballRise": 14, "fireballWindupSteps": 9, "fireballCooldownSteps": 10, "biteDistance": 24, "biteLungeSpeed": 12, "biteCooldownSteps": 30, "sightRangeX": 40, "sightRangeY": 20,
              {{ValidPacing}}, {{overrides}} "stamina": { "maxStamina": 70, "recoveryPerSecond": 12, "costs": {} } }
            """
    );

    [Fact]
    public void ReadsTheMultipliersPerLevel() 
    {
        ParseWith(""" "sightMultipliers": { "1": 0.1, "3": 2 }, """);

        Assert.Equal(
            expected: new Dictionary<int, float> { [1] = 0.1f, [3] = 2f },
            actual: _scittertooth.SightMultiplierByLevel
        );
    }

    [Fact]
    public void TheSectionIsOptional()
    {
        ParseWith("");

        Assert.Empty(_scittertooth.SightMultiplierByLevel);
    }

    [Theory]
    [InlineData(""" "sightMultipliers": { "1": -0.5 }, """)]
    [InlineData(""" "sightMultipliers": { "6": 1 }, """)]
    [InlineData(""" "sightMultipliers": { "-1": 1 }, """)]
    [InlineData(""" "sightMultipliers": { "two": 1 }, """)]
    public void RejectsNegativeMultipliersAndUnknownLevels(string overrides) =>
        Assert.Throws<FormatException>(() => ParseWith(overrides));
}
