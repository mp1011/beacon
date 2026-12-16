namespace Beacon.WorldMapEditor.Commands.Files;

/// <summary>
/// Writes the regions to their file, keeping its line endings. <see cref="SaveWorld"/> clears the unsaved-changes flag.
/// </summary>
public sealed class SaveWorldRegions(FormatWorldRegions format)
{
    public void Execute(EditorState state)
    {
        var json = format.Execute(state.Regions);
        if (File.Exists(state.RegionsPath) && File.ReadAllText(state.RegionsPath).Contains("\r\n"))
        {
            json = json.ReplaceLineEndings("\r\n");
        }

        Directory.CreateDirectory(Path.GetDirectoryName(state.RegionsPath)!);
        File.WriteAllText(state.RegionsPath, contents: json);
    }
}
