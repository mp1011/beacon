namespace Beacon.Core.Tests;

/// <summary>Builds the real enemy damage for tests.</summary>
internal static class TestDamage
{
    /// <summary>Damage in one unbounded Dark Level band, so every tile takes the multiplier.</summary>
    public static DamageEnemy Scaled(float multiplier) =>
        new(new FindEnemyDarkBand(TestDarkLevels.Finder(Everywhere(multiplier))));

    /// <summary>Damage without bands, so unscaled.</summary>
    public static DamageEnemy Unscaled() => new(new FindEnemyDarkBand(TestDarkLevels.Finder(new DarkLevelBands())));

    public static DarkLevelBands Everywhere(float multiplier) => new()
    {
        Bands = [new(UpToDistance: null, StaminaLimit: 0, DamageTakenMultiplier: multiplier)],
    };
}
