namespace Beacon.Core.Models.Actors;

/// <summary>
/// The kinds of enemy the game has code for: a C# class and its behavior graph. Content (<c>enemies.json</c>) defines
/// any number of types of each. A new kind is added here, in <see cref="CreateEnemyTemplate"/> and in the per-kind hooks.
/// </summary>
public static class EnemyKinds
{
    public const string Orc = "orc";
    public const string JawBat = "jawbat";
    public const string Scittertooth = "scittertooth";

    public static IReadOnlyList<string> All { get; } = [Orc, JawBat, Scittertooth];

    /// <summary>The animation an enemy of the kind starts in: a JawBat is always in the air.</summary>
    public static string StartAnimation(string kind) => kind == JawBat ? EnemyAnimations.Flying : EnemyAnimations.Idle;
}
