namespace Beacon.Core.Models.Animation;

/// <summary>
/// The frames of a sprite sheet image, by animation name. Each animation is a list of variants, each a list of
/// frames in play order; only the first variant is used so far.
/// </summary>
public sealed class SpriteSheet(
    IReadOnlyDictionary<string, IReadOnlyList<IReadOnlyList<SpriteFrame>>> animations,
    string image = "",
    int? duration = null,
    IReadOnlyDictionary<string, int>? animationDurations = null)
{
    /// <summary>Fixed steps a frame is shown for when nothing says otherwise: 1/6 s.</summary>
    public const int DefaultFrameDuration = 10;

    /// <summary>Default fixed steps per frame for the whole sheet, if it sets one.</summary>
    public int? Duration { get; } = duration;

    /// <summary>Default fixed steps per frame of the animations that set one, by name.</summary>
    public IReadOnlyDictionary<string, int> AnimationDurations { get; } = animationDurations ?? new Dictionary<string, int>();

    /// <summary>
    /// Fixed steps a frame of the named animation is shown for, from the most specific place filled in: the frame, its
    /// animation, the sheet, else <see cref="DefaultFrameDuration"/>.
    /// </summary>
    public static int ResolveDuration(
        SpriteFrame frame,
        string animation,
        IReadOnlyDictionary<string, int> animationDurations,
        int? sheetDuration) =>
        frame.Duration
        ?? (animationDurations.TryGetValue(
            key: animation,
            value: out var steps
        ) ? steps : sheetDuration ?? DefaultFrameDuration);

    /// <summary>File name of the image the frames' regions are in.</summary>
    public string Image { get; } = image;

    /// <summary>A sheet with no animations, used before one is loaded.</summary>
    public static SpriteSheet Empty { get; } = new(new Dictionary<string, IReadOnlyList<IReadOnlyList<SpriteFrame>>>());

    public IReadOnlyDictionary<string, IReadOnlyList<IReadOnlyList<SpriteFrame>>> Animations { get; } = animations;
}
