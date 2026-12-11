namespace Beacon.Core.Models.Animation;

/// <summary>An actor's sprite sheets, the animation it is playing and where it is in it.</summary>
public sealed class ActorSprite
{
    /// <summary>The actor's animations may be spread over several sheets. A name in more than one is taken from the first.</summary>
    public IReadOnlyList<SpriteSheet> Sheets { get; set; } = [];

    /// <summary>Name of the playing animation in <see cref="Sheets"/>.</summary>
    public string Animation { get; set; } = "";

    /// <summary>Index of the shown frame in <see cref="Frames"/>.</summary>
    public int Frame { get; set; }

    /// <summary>Fixed steps the current frame has been shown for.</summary>
    public int StepsOnFrame { get; set; }

    /// <summary>Whether the animation wraps after its last frame. When false it stops there and sets <see cref="Finished"/>.</summary>
    public bool Loops { get; set; } = true;

    /// <summary>When set, the animation plays up to this frame and stays on it until a new animation starts.</summary>
    public int? HoldFrame { get; set; }

    /// <summary>True once a non-looping animation has shown its last frame for its full time.</summary>
    public bool Finished { get; set; }

    /// <summary>
    /// When set, whether to draw the art mirrored regardless of the actor's facing: a turn's art starts on the old facing
    /// and ends on the new one.
    /// </summary>
    public bool? MirrorOverride { get; set; }

    /// <summary>The playing animation's frames; empty when no sheet has such an animation.</summary>
    public IReadOnlyList<SpriteFrame> Frames => FramesOf(Animation);

    /// <summary>Fixed steps the shown frame lasts (see <see cref="SpriteSheet.ResolveDuration"/>).</summary>
    public int FrameDuration => SheetOf(Animation) is { } sheet && Frame < Frames.Count
        ? SpriteSheet.ResolveDuration(Frames[Frame], Animation, sheet.AnimationDurations, sheetDuration: sheet.Duration)
        : SpriteSheet.DefaultFrameDuration;

    /// <summary>The frames of the named animation; empty when no sheet has such an animation.</summary>
    public IReadOnlyList<SpriteFrame> FramesOf(string animation) =>
        SheetOf(animation) is { } sheet && sheet.Animations[animation].Count > 0 ? sheet.Animations[animation][0] : [];

    /// <summary>The sheet holding the named animation, or null.</summary>
    public SpriteSheet? SheetOf(string animation) => Sheets.FirstOrDefault(sheet => sheet.Animations.ContainsKey(animation));
}
