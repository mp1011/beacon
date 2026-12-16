namespace Beacon.WorldMapEditor.Commands.Files;

/// <summary>The text of <c>world_generation.json</c>: one setting a line, in the file's order.</summary>
public sealed class FormatWorldGenerationSettings
{
    public string Execute(WorldGenerationSettings settings)
    {
        var lines = SettingFields.All.Select(field => $"  \"{field.Name}\": {field.Text(settings)}");
        return $"{{\n{string.Join(separator: ",\n", values: lines)}\n}}\n";
    }
}
