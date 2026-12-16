namespace Beacon.WorldMapEditor.Commands.Files;

/// <summary>
/// Writes the Beacons to their file, keeping its line endings. <see cref="SaveWorld"/> clears the unsaved-changes flag.
/// </summary>
public sealed class SaveWorldBeacons(FormatWorldBeacons format)
{
    public void Execute(EditorState state)
    {
        var json = format.Execute(state.Beacons);
        if (File.Exists(state.BeaconsPath) && File.ReadAllText(state.BeaconsPath).Contains("\r\n"))
        {
            json = json.ReplaceLineEndings("\r\n");
        }

        Directory.CreateDirectory(Path.GetDirectoryName(state.BeaconsPath)!);
        File.WriteAllText(state.BeaconsPath, contents: json);
    }
}
