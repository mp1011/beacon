namespace Beacon.AnimationEditor.Commands.Files;

/// <summary>Writes the document back to its JSON file and clears the unsaved-changes flag.</summary>
public sealed class SaveAnimationDocument(FormatAnimationJson formatAnimationJson)
{
    public void Execute(EditorState state)
    {
        File.WriteAllText(state.Document.Path, contents: formatAnimationJson.Execute(state.Document));
        state.Dirty = false;
    }
}
