namespace Beacon.WorldMapEditor.Models.Generation;

/// <summary>
/// One setting as the config file and the panel know it: its JSON name, the panel group it is shown under, whether it
/// takes only whole numbers, and how to read and replace it.
/// </summary>
public sealed record SettingField(
    string Name,
    string Group,
    bool IsWhole,
    Func<WorldGenerationSettings, double> Get,
    Func<WorldGenerationSettings, double, WorldGenerationSettings> With)
{
    /// <summary>True for a field the file writes with a decimal point even when it is a whole number.</summary>
    public bool KeepsDecimal { get; init; }

    /// <summary>The value as the file and the panel write it.</summary>
    public string Text(WorldGenerationSettings settings)
    {
        var text = Get(settings).ToString(CultureInfo.InvariantCulture);
        return KeepsDecimal && text.All(c => char.IsAsciiDigit(c) || c == '-') ? $"{text}.0" : text;
    }
}
