namespace Beacon.AnimationEditor.Models.Editing;

/// <summary>The part of a frame a mouse drag changes.</summary>
public enum DragHandle
{
    None,
    RegionLeft,
    RegionTop,
    RegionRight,
    RegionBottom,
    HitboxMove,
    HitboxTopLeft,
    HitboxTopRight,
    HitboxBottomLeft,
    HitboxBottomRight,
    Origin,
    NewHitbox,
}
