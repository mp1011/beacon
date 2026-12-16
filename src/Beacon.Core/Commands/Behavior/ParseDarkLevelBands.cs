namespace Beacon.Core.Commands.Behavior;

/// <summary>
/// Reads the Dark Level bands JSON (<c>{ "killDistance": 4, "pushSpeed": 384, "bands": [ { "upToDistance": 20, "staminaLimit": 0,
/// "staminaRecoveryMultiplier": 1, "damageTakenMultiplier": 1, "speedMultiplier": 1, "sightMultiplier": 1,
/// "respawnHpLimit": 0 }, ... ] }</c>) into <see cref="DarkLevelBands"/>. Throws <see cref="FormatException"/> unless
/// there are <see cref="DarkLevelBands.BandCount"/> bands, the bounds ascend, only the last band has no bound,
/// <c>killDistance</c> is at least 0 and below the first bound, and <c>pushSpeed</c> is not negative.
/// </summary>
public sealed class ParseDarkLevelBands(DarkLevelBands darkLevelBands)
{
    public void Execute(string json)
    {
        using var document = JsonDocument.Parse(json);
        var bands = new List<DarkLevelBand>();
        foreach (var band in document.RootElement.GetProperty("bands").EnumerateArray())
        {
            var hasBound = band.TryGetProperty(propertyName: "upToDistance", value: out var upTo);
            float? bound = hasBound ? upTo.GetSingle() : null;
            if (bands.Count > 0 && (bands[^1].UpToDistance is not { } previous || bound <= previous))
            {
                throw new FormatException(
                    "Dark Level band bounds must ascend, and only the last band may leave out upToDistance."
                );
            }

            bands.Add(new DarkLevelBand(
                UpToDistance: bound,
                StaminaLimit: band.GetProperty("staminaLimit").GetInt32(),
                StaminaRecoveryMultiplier: band.GetProperty("staminaRecoveryMultiplier").GetSingle(),
                DamageTakenMultiplier: band.GetProperty("damageTakenMultiplier").GetSingle(),
                SpeedMultiplier: band.GetProperty("speedMultiplier").GetSingle(),
                SightMultiplier: band.GetProperty("sightMultiplier").GetSingle(),
                RespawnHpLimit: band.GetProperty("respawnHpLimit").GetInt32()
            ));
        }

        if (bands.Count != DarkLevelBands.BandCount)
        {
            throw new FormatException($"Expected {DarkLevelBands.BandCount} Dark Level bands, not {bands.Count}.");
        }

        var killDistance = document.RootElement.GetProperty("killDistance").GetSingle();
        if (killDistance < 0 || killDistance >= bands[0].UpToDistance)
        {
            throw new FormatException("killDistance must be at least 0 and below the first Dark Level band's bound.");
        }

        var pushSpeed = document.RootElement.GetProperty("pushSpeed").GetInt32();
        if (pushSpeed < 0)
        {
            throw new FormatException("pushSpeed must not be negative.");
        }

        darkLevelBands.Bands = bands;
        darkLevelBands.KillDistance = killDistance;
        darkLevelBands.PushSpeed = pushSpeed;
    }
}
