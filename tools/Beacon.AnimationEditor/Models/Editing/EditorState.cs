namespace Beacon.AnimationEditor.Models.Editing;

/// <summary>Everything the editor window shows and changes. Only variant 0 of an animation is edited.</summary>
public sealed class EditorState
{
    public AnimationDocument Document { get; set; } = AnimationDocument.Empty;

    /// <summary>The sheet image's size in pixels; a region is kept inside it.</summary>
    public Size ImageSize { get; set; }

    public string AnimationName { get; set; } = "";

    public int FrameIndex { get; set; }

    public EditMode Mode { get; set; }

    /// <summary>True while the frames cycle on their own; editing is off.</summary>
    public bool Animating { get; set; }

    /// <summary>True when there are changes not yet saved.</summary>
    public bool Dirty { get; set; }

    public DragState? Drag { get; set; }

    /// <summary>How long the game shows the current frame, in milliseconds.</summary>
    public int FrameMilliseconds => (int)(1000
        * FixedStepAccumulator.StepSeconds
        * (FrameIndex < Frames.Count
            ? SpriteSheet.ResolveDuration(
                Frames[FrameIndex],
                AnimationName,
                Document.AnimationDurations,
                sheetDuration: Document.Duration
            )
            : SpriteSheet.DefaultFrameDuration));

    /// <summary>The frames of the animation being edited (variant 0), or none.</summary>
    public List<SpriteFrame> Frames =>
        Document.Animations.TryGetValue(
            key: AnimationName,
            value: out var variants
        ) && variants.Count > 0 ? variants[0] : [];
}
