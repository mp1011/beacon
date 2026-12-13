namespace Beacon.Core.Models.Actors;

/// <summary>What the HUD shows about the player: health in hitpoints, and a count of lights.</summary>
public sealed class PlayerVitals : IHitpoints
{
    public const int MaxLights = 9;
    public const int HitpointsPerHeart = 10;

    public int Health { get; set; } = 3 * HitpointsPerHeart;
    public int MaxHealth { get; set; } = 3 * HitpointsPerHeart;
    public int Lights { get; set; } = 3;
}
