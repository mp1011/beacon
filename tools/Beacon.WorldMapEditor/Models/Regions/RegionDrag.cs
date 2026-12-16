namespace Beacon.WorldMapEditor.Models.Regions;

/// <summary>
/// A drag in progress: what it changes, the region's bounds when it began (empty for a new region), and where the mouse
/// went down, both on the screen and in the world (in tiles, unrounded). <see cref="Moved"/> is set once the mouse has
/// travelled far enough for the press not to be a click.
/// </summary>
public sealed record RegionDrag(
    RegionDragHandle Handle,
    Rectangle Start,
    Point StartScreen,
    double StartX,
    double StartY,
    bool Moved = false
);
