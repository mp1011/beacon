namespace Beacon.Core.Models.Behavior;

/// <summary>How hard and how long a hit kicks an enemy back, read from <c>knockback.json</c> (see <c>ParseKnockbackSettings</c>).</summary>
public sealed class KnockbackSettings
{
    /// <summary>Subpixels per fixed step of the kickback.</summary>
    public int Speed { get; set; }

    /// <summary>Fixed steps the kickback lasts.</summary>
    public int Steps { get; set; }
}
