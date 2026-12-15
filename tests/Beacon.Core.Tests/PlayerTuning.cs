namespace Beacon.Core.Tests;

/// <summary>
/// The values a freshly constructed <see cref="Player"/> stands on before its stats file is loaded, for attribute
/// arguments that cannot read an instance. Never the shipped <c>player.stats.json</c>.
/// </summary>
public static class PlayerTuning
{
    public const int MoveSpeed = 383;
    public const int Acceleration = 48;
    public const int Deceleration = 64;
    public const int ReleasedJumpSpeed = 768;
    public const int CoyoteSteps = 6;
    public const int JumpBufferSteps = 6;
    public const int StompBounceSpeed = 1024;
    public const int StompDamage = 1;
}
