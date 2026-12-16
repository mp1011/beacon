namespace Beacon.Core.Tests.Commands.Behavior;

public class ParseJawBatStatsTests
{
    private const string Stamina = """{ "maxStamina": 70, "recoveryPerSecond": 12, "costs": { "attack": 1, "flap": 2 } }""";

    private const string Tuning =
        """
        "flapBoost": 300, "minFlapDuration": 1, "hoverFlapDuration": 3, "maxFlapDuration": 5, "pixelsPerFlapStep": 2,
        "driftSpeed": 10, "driftRange": 11, "chasingSpeed": 12, "heightAbovePlayer": 13, "offsetBesidePlayer": 14,
        "aggroRangeX": 15, "aggroRangeY": 16, "biteRange": 17, "biteHop": 18, "bitingSpeed": 19, "bumpBounce": 20,
        "recoverHeight": 21
        """;

    private readonly JawBat _jawBat = new();

    private void Parse(string json) => new ParseJawBatStats(new ParseEnemyStamina()).Execute(jawBat: _jawBat, json);

    [Fact]
    public void SetsHitpointsBiteDamageAndStamina()
    {
        Parse($$"""{ "hitpoints": 8, "biteDamage": 2, {{Tuning}}, "stamina": {{Stamina}} }""");

        Assert.Equal(
            expected: (8, 8, 2, 70, 12),
            actual: (_jawBat.MaxHealth, _jawBat.Health, _jawBat.BiteDamage, _jawBat.MaxStamina, _jawBat.StaminaRecoveryPerSecond)
        );
    }

    [Fact]
    public void SetsTheFlapCost()
    {
        Parse($$"""{ "hitpoints": 8, "biteDamage": 2, {{Tuning}}, "stamina": {{Stamina}} }""");

        Assert.Equal(expected: 2, actual: _jawBat.StaminaCosts[EnemyActions.Flap]);
    }

    [Fact]
    public void SetsTheTuning()
    {
        Parse($$"""{ "hitpoints": 8, "biteDamage": 2, {{Tuning}}, "stamina": {{Stamina}} }""");

        Assert.Equal(
            expected: new[] { 300, 1, 3, 5, 2, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21 },
            actual: new[]
            {
                _jawBat.FlapBoost, _jawBat.MinFlapDuration, _jawBat.HoverFlapDuration, _jawBat.MaxFlapDuration,
                _jawBat.PixelsPerFlapStep, _jawBat.DriftSpeed, _jawBat.DriftRange, _jawBat.ChasingSpeed,
                _jawBat.HeightAbovePlayer, _jawBat.OffsetBesidePlayer, _jawBat.AggroRangeX, _jawBat.AggroRangeY,
                _jawBat.BiteRange, _jawBat.BiteHop, _jawBat.BitingSpeed, _jawBat.BumpBounce, _jawBat.RecoverHeight,
            }
        );
    }

    [Theory]
    [InlineData("\"flapBoost\": -1")]
    [InlineData("\"pixelsPerFlapStep\": 0")]
    [InlineData("\"minFlapDuration\": 9")]
    public void RejectsBadTuning(string replacement)
    {
        var name = replacement[..replacement.IndexOf(':')];
        var tuning = string.Join(
            separator: ", ",
            values: Tuning.Split(',').Select(part => part.Trim()).Where(part => part.Length > 0)
                .Select(part => part.StartsWith(name) ? replacement : part)
        );

        Assert.Throws<FormatException>(() => Parse($$"""{ "hitpoints": 8, "biteDamage": 2, {{tuning}}, "stamina": {{Stamina}} }"""));
    }

    [Fact]
    public void APlayerHitReducesTheConfiguredJawBatAndItDiesAtZero()
    {
        var player = new Player();
        Parse($$"""{ "hitpoints": {{player.DamageStrength * 2}}, "biteDamage": 2, {{Tuning}}, "stamina": {{Stamina}} }""");

        _jawBat.ChangeHealth(-player.DamageStrength);
        Assert.False(_jawBat.IsDead());

        _jawBat.ChangeHealth(-player.DamageStrength);
        Assert.True(_jawBat.IsDead());
    }

    [Theory]
    [InlineData("""{ "hitpoints": 0, "biteDamage": 3, TUNING, "stamina": STAMINA }""")]
    [InlineData("""{ "hitpoints": 30, "biteDamage": -1, TUNING, "stamina": STAMINA }""")]
    public void RejectsBadHitpointsAndDamage(string json)
    {
        var filled = json.Replace(oldValue: "STAMINA", newValue: Stamina).Replace(oldValue: "TUNING", newValue: Tuning);

        Assert.Throws<FormatException>(() => Parse(filled));
    }
}
