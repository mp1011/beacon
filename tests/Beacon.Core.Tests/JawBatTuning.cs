namespace Beacon.Core.Tests;

/// <summary>
/// The values a freshly constructed <see cref="JawBat"/> stands on before its stats file is loaded, for tests that need
/// a number up front. Never the shipped <c>jawbat.stats.json</c>.
/// </summary>
public static class JawBatTuning
{
    public const int FlapBoost = 544;
    public const int MinFlapDuration = 2;
    public const int HoverFlapDuration = 4;
    public const int MaxFlapDuration = 6;
    public const int PixelsPerFlapStep = 4;
    public const int DriftSpeed = 64;
    public const int DriftRange = TileMap.TileSize * 3 / 2;
    public const int ChasingSpeed = 256;
    public const int HeightAbovePlayer = TileMap.TileSize * 5 / 2;
    public const int OffsetBesidePlayer = TileMap.TileSize * 3 / 2;
    public const int AggroRangeX = 7 * TileMap.TileSize;
    public const int AggroRangeY = 5 * TileMap.TileSize;
    public const int BiteRange = TileMap.TileSize * 3;
    public const int BiteHop = 512;
    public const int BitingSpeed = 384;
    public const int BumpBounce = 768;
    public const int RecoverHeight = TileMap.TileSize * 3;
}
