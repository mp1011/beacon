namespace Beacon.Core.Tests;

/// <summary>
/// The values a freshly constructed <see cref="Orc"/> stands on before its stats file is loaded, for tests that need a
/// number up front. Never the shipped <c>orc.stats.json</c>.
/// </summary>
public static class OrcTuning
{
    public const int MoveSpeed = 191;
    public const int AggroRangeX = 6 * TileMap.TileSize;
    public const int AggroRangeY = 2 * TileMap.TileSize;
    public const int AttackDistance = TileMap.TileSize * 3 / 2;
    public const int SwingCooldownSteps = 15;
}
