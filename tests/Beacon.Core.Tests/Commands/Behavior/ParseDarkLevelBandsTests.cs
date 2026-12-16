namespace Beacon.Core.Tests.Commands.Behavior;

public class ParseDarkLevelBandsTests
{
    private readonly DarkLevelBands _bands = new();

    private void Parse(string json) => new ParseDarkLevelBands(_bands).Execute(json);

    /// <summary>JSON whose band <c>i</c> has the given bound (null leaves it out) and fields derived from <c>i</c>.</summary>
    private static string Json(params float?[] bounds) => JsonWith(killDistance: 0.5f, pushSpeed: 7, bounds);

    private static string JsonWith(float killDistance, int pushSpeed, params float?[] bounds)
    {
        var bands = bounds.Select((bound, i) => new Dictionary<string, object?>
        {
            ["upToDistance"] = bound,
            ["staminaLimit"] = 10 + i,
            ["staminaRecoveryMultiplier"] = 20 + i,
            ["damageTakenMultiplier"] = 30 + i,
            ["speedMultiplier"] = 40 + i,
            ["sightMultiplier"] = 50 + i,
            ["respawnHpLimit"] = 60 + i,
        }.Where(field => field.Value is not null).ToDictionary());
        return System.Text.Json.JsonSerializer.Serialize(new { killDistance, pushSpeed, bands });
    }

    [Fact]
    public void ReadsEveryFieldOfSixBandsInOrder()
    {
        Parse(Json(1, 2.5f, 3, 4, 5, null));

        float?[] bounds = [1, 2.5f, 3, 4, 5, null];
        Assert.Equal(
            expected: bounds.Select((bound, i) => new DarkLevelBand(
                UpToDistance: bound,
                StaminaLimit: 10 + i,
                StaminaRecoveryMultiplier: 20 + i,
                DamageTakenMultiplier: 30 + i,
                SpeedMultiplier: 40 + i,
                SightMultiplier: 50 + i,
                RespawnHpLimit: 60 + i
            )),
            actual: _bands.Bands
        );
    }

    [Theory]
    [InlineData(0)]
    [InlineData(0.75f)]
    public void ReadsTheKillDistanceAndPushSpeed(float killDistance)
    {
        Parse(JsonWith(killDistance, pushSpeed: 300, 1, 2, 3, 4, 5, null));

        Assert.Equal(expected: (killDistance, 300), actual: (_bands.KillDistance, _bands.PushSpeed));
    }

    [Theory]
    [InlineData(-1, 0)]
    [InlineData(1, 0)]
    [InlineData(2, 0)]
    [InlineData(0, -1)]
    public void RejectsAKillDistanceOrPushSpeedOutOfRange(float killDistance, int pushSpeed)
    {
        Assert.Throws<FormatException>(() => Parse(JsonWith(killDistance, pushSpeed, 1, 2, 3, 4, 5, null)));
    }

    [Fact]
    public void ReplacesBandsReadBefore()
    {
        Parse(Json(1, 2, 3, 4, 5, null));
        Parse(Json(6, 7, 8, 9, 10, null));

        Assert.Equal(expected: DarkLevelBands.BandCount, actual: _bands.Bands.Count);
        Assert.Equal(expected: 6, actual: _bands.Bands[0].UpToDistance);
    }

    [Fact]
    public void RejectsBoundsThatDoNotAscend()
    {
        Assert.Throws<FormatException>(() => Parse(Json(1, 2, 2, 4, 5, null)));
    }

    [Fact]
    public void RejectsAMissingBoundBeforeTheLastBand()
    {
        Assert.Throws<FormatException>(() => Parse(Json(1, 2, null, 4, 5, null)));
    }

    [Theory]
    [InlineData(DarkLevelBands.BandCount - 1)]
    [InlineData(DarkLevelBands.BandCount + 1)]
    public void RejectsAnyOtherNumberOfBands(int count)
    {
        var bounds = Enumerable.Range(start: 1, count).Select(i => i == count ? null : (float?)i).ToArray();

        Assert.Throws<FormatException>(() => Parse(Json(bounds)));
    }
}
