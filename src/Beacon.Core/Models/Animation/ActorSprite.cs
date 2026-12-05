namespace Beacon.Core.Models.Animation;

/// <summary>An actor's sprite sheet, the animation it is playing and where it is in it.</summary>
public sealed class ActorSprite
{
    /// <summary>Fixed steps each frame is shown for: 1/6 s.</summary>
    public const int FrameSteps = 10;

    public SpriteSheet Sheet { get; set; } = SpriteSheet.Empty;

    /// <summary>Name of the playing animation in <see cref="Sheet"/>.</summary>
    public string Animation { get; set; } = "";

    /// <summary>Index of the shown frame in <see cref="Frames"/>.</summary>
    public int Frame { get; set; }

    /// <summary>Fixed steps the current frame has been shown for.</summary>
    public int StepsOnFrame { get; set; }

    /// <summary>The playing animation's frames; empty when the sheet has no such animation.</summary>
    public IReadOnlyList<SpriteFrame> Frames => FramesOf(Animation);

    /// <summary>The frames of the named animation; empty when the sheet has no such animation.</summary>
    public IReadOnlyList<SpriteFrame> FramesOf(string animation) =>
        Sheet.Animations.TryGetValue(animation, out var variants) && variants.Count > 0 ? variants[0] : [];
}
