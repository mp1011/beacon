namespace Beacon.AnimationEditor.Models.Editing;

/// <summary>
/// A sprite sheet's JSON as the editor holds it: animation name to variants to frames, in file order. Frames are
/// replaced in place as they are edited.
/// </summary>
public sealed class AnimationDocument(
    string path,
    OrderedDictionary<string, List<List<SpriteFrame>>> animations,
    int? duration = null,
    IReadOnlyDictionary<string, int>? animationDurations = null)
{
    /// <summary>The sheet's default frame duration, if it sets one.</summary>
    public int? Duration { get; } = duration;

    /// <summary>The default frame durations of the animations that set one, by name.</summary>
    public IReadOnlyDictionary<string, int> AnimationDurations { get; } = animationDurations ?? new Dictionary<string, int>();

    public static AnimationDocument Empty { get; } = new(path: "", animations: []);

    /// <summary>The JSON file it was read from and is saved to.</summary>
    public string Path { get; } = path;

    public OrderedDictionary<string, List<List<SpriteFrame>>> Animations { get; } = animations;
}
