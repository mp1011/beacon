namespace Beacon.Core.Models.Animation;

/// <summary>
/// The frames of a sprite sheet image, by animation name. Each animation is a list of variants, each a list of
/// frames in play order; only the first variant is used so far.
/// </summary>
public sealed class SpriteSheet(IReadOnlyDictionary<string, IReadOnlyList<IReadOnlyList<SpriteFrame>>> animations)
{
    /// <summary>A sheet with no animations, used before one is loaded.</summary>
    public static SpriteSheet Empty { get; } = new(new Dictionary<string, IReadOnlyList<IReadOnlyList<SpriteFrame>>>());

    public IReadOnlyDictionary<string, IReadOnlyList<IReadOnlyList<SpriteFrame>>> Animations { get; } = animations;
}
