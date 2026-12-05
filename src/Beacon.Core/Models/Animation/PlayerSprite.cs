namespace Beacon.Core.Models.Animation;

/// <summary>The player's sprite sheet and where the player is in its animation. Only the idle animation plays.</summary>
public sealed class PlayerSprite
{
    /// <summary>The animation that plays, whatever the player is doing.</summary>
    public const string Animation = "idle";

    /// <summary>Fixed steps each frame is shown for: 1/6 s.</summary>
    public const int FrameSteps = 10;

    public SpriteSheet Sheet { get; set; } = SpriteSheet.Empty;

    /// <summary>Index of the shown frame in <see cref="Frames"/>.</summary>
    public int Frame { get; set; }

    /// <summary>Fixed steps the current frame has been shown for.</summary>
    public int StepsOnFrame { get; set; }

    /// <summary>The playing animation's frames; empty when the sheet has no such animation.</summary>
    public IReadOnlyList<SpriteFrame> Frames =>
        Sheet.Animations.TryGetValue(Animation, out var variants) && variants.Count > 0 ? variants[0] : [];
}
