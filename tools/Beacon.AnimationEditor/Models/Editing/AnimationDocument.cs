namespace Beacon.AnimationEditor.Models.Editing;

/// <summary>
/// A sprite sheet's JSON as the editor holds it: animation name to variants to frames, in file order. Frames are
/// replaced in place as they are edited.
/// </summary>
public sealed class AnimationDocument(string path, OrderedDictionary<string, List<List<SpriteFrame>>> animations)
{
    public static AnimationDocument Empty { get; } = new("", []);

    /// <summary>The JSON file it was read from and is saved to.</summary>
    public string Path { get; } = path;

    public OrderedDictionary<string, List<List<SpriteFrame>>> Animations { get; } = animations;
}
