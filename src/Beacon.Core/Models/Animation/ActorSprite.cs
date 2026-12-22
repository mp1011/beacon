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

    /// <summary>The frame a looping animation wraps to after its last one; the frames before it are not shown again.</summary>
    public int LoopStartFrame { get; set; }

    /// <summary>When set, the animation plays up to this frame and stays on it until a new animation starts.</summary>
    public int? HoldFrame { get; set; }

    /// <summary>True once a non-looping animation has shown its last frame for its full time.</summary>
    public bool Finished { get; set; }

    /// <summary>
    /// When set, whether to draw the art mirrored regardless of the actor's facing: a turn's art starts on the old facing
    /// and ends on the new one.
    /// </summary>
    public bool? MirrorOverride { get; set; }

    /// <summary>Whether the art, and so every box on it, is mirrored: <see cref="MirrorOverride"/>, else the facing.</summary>
    public bool Mirrors(bool facingLeft) => MirrorOverride ?? facingLeft;

    /// <summary>
    /// The actor's box, relative to its position: the shown frame's hitbox hung from the frame's origin, reflected about
    /// the position when mirrored. With no frame to show, <paramref name="fallback"/>.
    /// </summary>
    public PixelRect BodyBox(bool facingLeft, PixelRect fallback)
    {
        var frames = Frames;
        var box = Frame < frames.Count
            ? frames[Frame].Hitbox with
            {
                X = frames[Frame].Hitbox.X - frames[Frame].Origin.X,
                Y = frames[Frame].Hitbox.Y - frames[Frame].Origin.Y,
            }
            : fallback;
        return Mirrors(facingLeft) ? box with { X = -(box.X + box.Width) } : box;
    }

    /// <summary>How long the hurt flash lasts, in fixed steps.</summary>
    public const int HurtFlashSteps = 12;

    /// <summary>The last steps of the hurt flash, over which it fades out; before them it is at full strength.</summary>
    public const int HurtFlashFadeSteps = 10;

    /// <summary>Fixed steps of hurt flash left, whatever animation plays meanwhile.</summary>
    public int HurtFlashStepsLeft { get; set; }

    /// <summary>How strongly the shown frame's colours are transformed by a hurt: 1 fully, 0 not at all.</summary>
    public float HurtFlashStrength => Math.Clamp(
        value: HurtFlashStepsLeft / (float)HurtFlashFadeSteps,
        min: 0f,
        max: 1f
    );

    /// <summary>How many hues the hurt flash cycles through, one full turn of the colour wheel over the flash.</summary>
    public const int HurtFlashHues = 8;

    /// <summary>Which of the <see cref="HurtFlashHues"/> the hurt flash shows now, from 0.</summary>
    public int HurtFlashHue => Math.Min(
        val1: (HurtFlashSteps - HurtFlashStepsLeft) * HurtFlashHues / HurtFlashSteps,
        val2: HurtFlashHues - 1
    );

    /// <summary>The playing animation's frames; empty when no sheet has such an animation.</summary>
    public IReadOnlyList<SpriteFrame> Frames => FramesOf(Animation);

    /// <summary>When set, how long every frame lasts, in place of the sheet's durations, until a new animation starts.</summary>
    public int? FrameDurationOverride { get; set; }

    /// <summary>
    /// Fixed steps the shown frame lasts: <see cref="FrameDurationOverride"/>, else as the sheet says
    /// (see <see cref="SpriteSheet.ResolveDuration"/>).
    /// </summary>
    public int FrameDuration => FrameDurationOverride
        ?? (SheetOf(Animation) is { } sheet && Frame < Frames.Count
        ? SpriteSheet.ResolveDuration(Frames[Frame], Animation, sheet.AnimationDurations, sheetDuration: sheet.Duration)
        : SpriteSheet.DefaultFrameDuration);

    /// <summary>The frames of the named animation; empty when no sheet has such an animation.</summary>
    public IReadOnlyList<SpriteFrame> FramesOf(string animation) =>
        SheetOf(animation) is { } sheet && sheet.Animations[animation].Count > 0 ? sheet.Animations[animation][0] : [];

    /// <summary>The sheet holding the named animation, or null.</summary>
    public SpriteSheet? SheetOf(string animation) => Sheets.FirstOrDefault(sheet => sheet.Animations.ContainsKey(animation));

    /// <summary>Plays the player's Hurt animation from the start, once, and starts the hurt flash.</summary>
    public void StartHurt()
    {
        Animation = PlayerAnimations.Hurt;
        Frame = 0;
        StepsOnFrame = 0;
        Loops = false;
        HoldFrame = null;
        Finished = false;
        MirrorOverride = null;
        HurtFlashStepsLeft = HurtFlashSteps;
    }
}
