namespace Beacon.Core.Models.Behavior;

/// <summary>
/// The Stamina Limit of a tile by its light distance (see <c>FindStaminaLimit</c>), read from
/// <c>stamina_bands.json</c>. Bands are ordered by ascending bound; only the last may have no bound.
/// </summary>
public sealed class StaminaBands
{
    public List<StaminaBand> Bands { get; set; } = [];
}

/// <summary>Tiles up to <see cref="UpToDistance"/> tiles from the Beacon (any distance, when null) cap stamina at <see cref="Limit"/>.</summary>
public sealed record StaminaBand(float? UpToDistance, int Limit);
