namespace Beacon.Core.Models.Actors;

/// <summary>
/// What the HUD shows about the player: health in hitpoints, and the Light Charges they hold. Only gameplay changes
/// Light Charges, through <see cref="TrySpendLightCharge"/> and <see cref="GainLightCharge"/>.
/// </summary>
public sealed class PlayerVitals : IHitpoints
{
    /// <summary>The most Light Charges the player can hold; the HUD shows them as a single digit.</summary>
    public const int MaxLightCharges = 9;
    public const int HitpointsPerHeart = 10;

    public int Health { get; set; } = 3 * HitpointsPerHeart;
    public int MaxHealth { get; set; } = 3 * HitpointsPerHeart;

    /// <summary>Charges held, 0 to <see cref="MaxLightCharges"/>. Starts at 3.</summary>
    public int LightCharges { get; set; } = 3;

    /// <summary>Spends one Light Charge. With none left it changes nothing and returns false.</summary>
    public bool TrySpendLightCharge()
    {
        if (LightCharges <= 0)
        {
            return false;
        }

        LightCharges--;
        return true;
    }

    /// <summary>Gains one Light Charge, up to <see cref="MaxLightCharges"/>.</summary>
    public void GainLightCharge() => LightCharges = Math.Min(val1: LightCharges + 1, val2: MaxLightCharges);
}
