namespace Beacon.Core.Models.Level;

/// <summary>The sprite sheets every Beacon draws from, read once at load time.</summary>
public sealed class BeaconSheets
{
    public IReadOnlyList<SpriteSheet> Sheets { get; set; } = [];
}
