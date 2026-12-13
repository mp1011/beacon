namespace Beacon.AnimationEditor.Models.Editing;

/// <summary>Which of a frame's optional hitboxes an edit mode works on.</summary>
public static class OptionalHitboxes
{
    public static bool EditsOptionalHitbox(this EditMode mode) =>
        mode is EditMode.DamageHitbox or EditMode.WeakspotHitbox;

    /// <summary>The box the mode edits, or null if the frame has none or the mode edits no optional box.</summary>
    public static PixelRect? OptionalHitbox(this SpriteFrame frame, EditMode mode) =>
        mode switch
        {
            EditMode.DamageHitbox => frame.DamageHitbox,
            EditMode.WeakspotHitbox => frame.WeakspotHitbox,
            _ => null,
        };

    /// <summary>The frame with the mode's box replaced, unchanged in a mode that edits no optional box.</summary>
    public static SpriteFrame WithOptionalHitbox(this SpriteFrame frame, EditMode mode, PixelRect? box) =>
        mode switch
        {
            EditMode.DamageHitbox => frame with { DamageHitbox = box },
            EditMode.WeakspotHitbox => frame with { WeakspotHitbox = box },
            _ => frame,
        };
}
