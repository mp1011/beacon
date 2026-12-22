namespace Beacon.WorldMapEditor.Models.Enemies;

/// <summary>
/// An enemy being dragged: its index, the tile it was on when the mouse went down, where that was, both on the screen and
/// as a tile. <see cref="Moved"/> is set once the mouse has travelled far enough for the press not to be a click.
/// </summary>
public sealed record EnemyDrag(
    int Index,
    TileCoordinate Start,
    TileCoordinate Press,
    Point StartScreen,
    bool Moved = false
);
