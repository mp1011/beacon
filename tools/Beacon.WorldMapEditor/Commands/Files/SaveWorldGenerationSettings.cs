namespace Beacon.WorldMapEditor.Commands.Files;

/// <summary>
/// Writes the settings back to their config file, keeping its line endings, and clears the unsaved-changes flag.
/// </summary>
public sealed class SaveWorldGenerationSettings(FormatWorldGenerationSettings format)
{
    public void Execute(EditorState state)
    {
        if (state.Settings is not { } settings)
        {
            return;
        }

        var json = format.Execute(settings);
        if (File.Exists(state.ConfigPath) && File.ReadAllText(state.ConfigPath).Contains("\r\n"))
        {
            json = json.ReplaceLineEndings("\r\n");
        }

        File.WriteAllText(state.ConfigPath, contents: json);
        state.Dirty = false;
    }
}
