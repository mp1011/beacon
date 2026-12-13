namespace Beacon.AnimationEditor.Models.Editing;

/// <summary>Which part of the frame the mouse edits.</summary>
public enum EditMode
{
    None,
    Region,
    Hitbox,
    DamageHitbox,
    WeakspotHitbox,
    Origin,
}
