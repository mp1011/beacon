namespace Beacon.RegionEditor.Commands.Files;

/// <summary>Writes the document back to its JSON file and clears the unsaved-changes flag.</summary>
public sealed class SaveRegionDocument(FormatRegionJson formatRegionJson)
{
    public void Execute(EditorState state)
    {
        File.WriteAllText(state.Document.Path, contents: formatRegionJson.Execute(state.Document));
        state.Dirty = false;
    }
}
