namespace Beacon.AnimationEditor.Commands.Files;

/// <summary>Reads a sprite sheet's JSON into the editor and shows the first frame of the first animation.</summary>
public sealed class OpenAnimationDocument(ParseSpriteSheet parseSpriteSheet)
{
    public void Execute(EditorState state, string jsonPath, Size imageSize)
    {
        var json = File.ReadAllText(jsonPath);
        var sheet = parseSpriteSheet.Execute(json);

        // The parsed sheet is keyed without order; the file's own order is kept so a save does not reorder it.
        using var file = JsonDocument.Parse(json);
        var animations = new OrderedDictionary<string, List<List<SpriteFrame>>>();
        foreach (var animation in file.RootElement.GetProperty("animations").EnumerateObject())
        {
            animations[animation.Name] = sheet.Animations[animation.Name].Select(variant => variant.ToList()).ToList();
        }

        state.Document = new AnimationDocument(jsonPath, animations, sheet.Duration, sheet.AnimationDurations);
        state.ImageSize = imageSize;
        state.AnimationName = animations.Count > 0 ? animations.GetAt(0).Key : "";
        state.FrameIndex = 0;
        state.Animating = false;
        state.Drag = null;
        state.Dirty = false;
    }
}
