namespace Beacon.Core.Models.Behavior;

/// <summary>The names of enemy actions that can cost stamina, as an enemy's stamina JSON lists them under <c>costs</c>.</summary>
public static class EnemyActions
{
    public const string Attack = "attack";
    public const string Flap = "flap";

    public static IReadOnlyList<string> All { get; } = [Attack, Flap];
}
