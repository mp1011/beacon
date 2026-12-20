namespace Beacon.Web.Models.Level;

/// <summary>Which enemy test map is loaded now, if any, so that a restart can load it again.</summary>
public sealed class EnemyTestState
{
    /// <summary>The name of the enemy type of the loaded test map; null while any other level or the world is loaded.</summary>
    public string? Name { get; set; }
}
