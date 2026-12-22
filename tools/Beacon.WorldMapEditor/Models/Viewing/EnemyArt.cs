namespace Beacon.WorldMapEditor.Models.Viewing;

/// <summary>How an enemy type looks on the map: a frame and the sheet it is cut from.</summary>
public sealed record EnemyArt(Image Sheet, SpriteFrame Frame);
