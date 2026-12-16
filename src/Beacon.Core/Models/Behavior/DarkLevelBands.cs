namespace Beacon.Core.Models.Behavior;

/// <summary>
/// The scaling values of each Dark Level by light distance (see <c>FindDarkLevel</c>), read from
/// <c>dark_level_bands.json</c>. A band's index is its Dark Level. Bands are ordered by ascending bound; only the last
/// may have no bound.
/// </summary>
public sealed class DarkLevelBands
{
    public const int BandCount = 6;
    public const int MaxLevel = BandCount - 1;

    public List<DarkLevelBand> Bands { get; set; } = [];

    /// <summary>
    /// The light distance, in tiles, at or within which an enemy dies at once (see <c>KillEnemyNearBeacon</c>); below
    /// level 0's bound. Null kills nothing.
    /// </summary>
    public float? KillDistance { get; set; }

    /// <summary>
    /// The speed, in subpixels per fixed step, at which an enemy in level 0 is pushed away from the light (see
    /// <c>RepelEnemyFromBeacon</c>).
    /// </summary>
    public int PushSpeed { get; set; }
}

/// <summary>
/// One Dark Level, covering tiles up to <see cref="UpToDistance"/> tiles from the Beacon (any distance, when null).
/// <see cref="StaminaLimit"/> caps enemy stamina; the multipliers scale each enemy's own stats; enemies with less
/// maximum health than <see cref="RespawnHpLimit"/> respawn.
/// </summary>
[ExceedsDependencyLimit("Parsed data, not dependencies: one value per thing a Dark Level scales.")]
public sealed record DarkLevelBand(
    float? UpToDistance,
    int StaminaLimit,
    float StaminaRecoveryMultiplier = 1,
    float DamageTakenMultiplier = 1,
    float SpeedMultiplier = 1,
    float SightMultiplier = 1,
    int RespawnHpLimit = 0
);
