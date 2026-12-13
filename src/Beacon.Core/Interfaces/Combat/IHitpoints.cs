namespace Beacon.Core.Interfaces.Combat;

/// <summary>Something that can be hurt. Change <see cref="Health"/> through <c>ChangeHealth</c>, which keeps it in range.</summary>
public interface IHitpoints
{
    int Health { get; set; }
    int MaxHealth { get; }
}

public static class HitpointsExtensions
{
    /// <summary>Adds hitpoints (negative to deduct them), keeping health from 0 to the maximum.</summary>
    public static void ChangeHealth(this IHitpoints actor, int change) =>
        actor.Health = Math.Clamp(value: actor.Health + change, min: 0, max: actor.MaxHealth);

    /// <summary>Whether no health is left.</summary>
    public static bool IsDead(this IHitpoints actor) => actor.Health <= 0;
}
